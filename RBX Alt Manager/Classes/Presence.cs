#pragma warning disable CS8632
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace RBX_Alt_Manager.Classes
{
    public static class Presence
    {
        public static Dictionary<UserPresenceType, Color> Colors = new Dictionary<UserPresenceType, Color> {
            { UserPresenceType.Online, Color.FromArgb(255, 0, 162, 255) },
            { UserPresenceType.InGame, Color.FromArgb(255, 2, 183, 87) },
            { UserPresenceType.InStudio, Color.FromArgb(255, 70, 41, 216) }
        };

        public static RestClient PresenceClient = new RestClient("https://presence.roblox.com/");

        /// <summary>When each user's presence was last read successfully. Rejoin only trusts presence that is fresh.</summary>
        public static readonly Dictionary<long, DateTime> UpdatedAt = new Dictionary<long, DateTime>();

        // Roblox answers anonymous presence requests with 403 "User is not authorized", so every request is sent
        // signed in as one of the saved accounts. A 403 that carries a new x-csrf-token is retried once with it.
        private static async Task<List<UserPresence>> Request(Account Auth, long[] UserIds)
        {
            for (int attempt = 0; attempt < 2; attempt++)
            {
                RestRequest request = new RestRequest("v1/presence/users", Method.Post).AddJsonBody(new { userIds = UserIds });

                if (Auth != null && !string.IsNullOrEmpty(Auth.SecurityToken))
                {
                    request.AddCookie(".ROBLOSECURITY", Auth.SecurityToken, "/", ".roblox.com");

                    if (!string.IsNullOrEmpty(Auth.CSRFToken)) request.AddHeader("X-CSRF-TOKEN", Auth.CSRFToken);
                }

                RestResponse Response = await PresenceClient.ExecuteAsync(request);

                if (Response.StatusCode == HttpStatusCode.Forbidden && Auth != null && attempt == 0
                    && Response.Headers?.FirstOrDefault(h => string.Equals(h.Name, "x-csrf-token", StringComparison.OrdinalIgnoreCase))?.Value is string token
                    && token.Length > 0 && token != Auth.CSRFToken)
                {
                    Auth.CSRFToken = token;
                    continue;
                }

                if (Response.IsSuccessful && JsonConvert.DeserializeObject(Response.Content) is JObject Data && Data.ContainsKey("userPresences"))
                    return Data["userPresences"].ToObject<List<UserPresence>>();

                throw new Exception($"Request failed with status code {Response.StatusCode}");
            }

            return null;
        }

        private static Account AnySignedIn() =>
            (AccountManager.LastValidAccount is Account last && !string.IsNullOrEmpty(last.SecurityToken)) ? last : AccountManager.AccountsList.FirstOrDefault(a => !string.IsNullOrEmpty(a.SecurityToken));

        public static async Task UpdatePresence(params long[] UserIds)
        {
            if (!Utilities.IsConnectedToInternet()) return;

            List<Account> Updated = new List<Account>();
            Exception Failure = null;

            // each saved account asks about itself with its own cookie, so privacy settings never hide its own game
            var Jobs = UserIds.Distinct().Select(async Id =>
            {
                Account Self = AccountManager.AccountsList.FirstOrDefault(a => a.UserID == Id);
                Account Auth = Self != null && !string.IsNullOrEmpty(Self.SecurityToken) ? Self : AnySignedIn();

                try { return await Request(Auth, new[] { Id }); }
                catch (Exception x) { Failure = x; return null; }
            }).ToList();

            foreach (List<UserPresence> List in await Task.WhenAll(Jobs))
                if (List != null)
                    foreach (UserPresence Presence in List)
                        if (AccountManager.AccountsList.FirstOrDefault(acc => acc.UserID == Presence.userId) is Account account)
                        {
                            account.Presence = Presence;
                            UpdatedAt[Presence.userId] = DateTime.Now;

                            Updated.Add(account);
                        }

            AccountManager.Instance.InvokeIfRequired(() => AccountManager.Instance.AccountsView.RefreshObjects(Updated));

            if (Updated.Count == 0 && Failure != null) throw Failure; // nothing came back at all: let the caller log it
        }

        public static async Task<Dictionary<long, UserPresence>> GetPresence(params long[] UserIds)
        {
            if (!Utilities.IsConnectedToInternet()) return null;

            try
            {
                List<UserPresence> List = await Request(AnySignedIn(), UserIds);

                return List?.ToDictionary(p => p.userId, p => p);
            }
            catch { return null; }
        }

        public static async Task<UserPresence> GetPresenceSingular(long UserId) => ((await GetPresence(UserId)) is Dictionary<long, UserPresence> Dict && Dict.ContainsKey(UserId)) ? Dict[UserId] : null;
    }

    public class UserPresence
    {
        public UserPresenceType userPresenceType { get; set; }
        public string lastLocation { get; set; }
        public long? placeId { get; set; }
        public long? rootPlaceId { get; set; }
        public string? gameId { get; set; }
        public long? universeId { get; set; }
        public long userId { get; set; }
        public DateTime lastOnline { get; set; }
    }

    public enum UserPresenceType
    {
        Offline,
        Online,
        InGame,
        InStudio
    }
}