using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Http;
using PlateformeKaypic.Services;

namespace PlateformeKaypic.Hubs
{
    public class LearningHub : Hub<ILearningHubClient>
    {
        private readonly ChatService _chatService;

        public LearningHub(ChatService chatService)
        {
            _chatService = chatService;
        }

        /// <summary>
        /// Diffusion globale (peu utilisé maintenant, mais pratique pour des tests).
        /// </summary>
        public async Task BroadcastMessage(string message)
        {
            // Saison / persona par défaut (salon Général)
            var teamSeasonId = _chatService.GetDefaultTeamSeasonId();
            var personaId = _chatService.GetDefaultGeneralPersonaId();

            // On enregistre en BD
            await _chatService.SaveMessageAsync(personaId, teamSeasonId, message);

            // On envoie à tous les clients
            await Clients.All.ReceiveMessage(FormatMessage(message));
        }

        /// <summary>
        /// Ajoute l'utilisateur courant dans un groupe SignalR (salon).
        /// Exemple de groupName : "TS-5-GENERAL" ou "TS-5-PARENTS".
        /// </summary>
        public async Task AddUserToGroup(string groupName)
        {
            if (string.IsNullOrWhiteSpace(groupName))
            {
                await Clients.Caller.Notify("⚠️ Nom de salon invalide.");
                return;
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
            await Clients.Caller.Notify($"👋 Vous avez rejoint le salon : {groupName}");
        }

        /// <summary>
        /// Envoie un message à un salon (groupe). 
        /// Côté client, on appelle : SendToGroup(groupName, payload).
        /// </summary>
        public async Task SendToGroup(string groupName, string message)
        {
            if (string.IsNullOrWhiteSpace(groupName) || string.IsNullOrWhiteSpace(message))
                return;

            // Récupérer le nom d'utilisateur depuis la session HTTP
            var httpContext = Context.GetHttpContext();
            var userName = httpContext?.Session.GetString("UserName") ?? "Invité";

            // On détermine quel TMessagingChatPersona utiliser selon le salon
            //  - TS-5-GENERAL  => McrId = 1 (par ex.)
            //  - TS-5-PARENTS  => McrId = 2 (par ex.)
            var chatPersonaId = _chatService.GetPersonaIdForRoom(groupName);

            // Id de saison par défaut (U16 2025)
            var teamSeasonId = _chatService.GetDefaultTeamSeasonId();

            // On enregistre en BD (le message que tu passes contient déjà "Nom : texte")
            await _chatService.SaveMessageAsync(chatPersonaId, teamSeasonId, message);

            // Diffusion à tous les clients connectés dans ce salon
            await Clients.Group(groupName)
                         .ReceiveMessage(FormatMessage(message));
        }

        public override async Task OnConnectedAsync()
        {
            await Clients.Caller.Notify("✅ Vous êtes maintenant connecté(e) au serveur de chat.");
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            await Clients.Caller.Notify("❌ Vous avez été déconnecté(e) du serveur de chat.");
            await base.OnDisconnectedAsync(exception);
        }

        /// <summary>
        /// Mise en forme du message pour l'affichage temps réel.
        /// </summary>
        private string FormatMessage(string original)
        {
            return $"[{DateTime.Now:HH:mm:ss}] {original}";
        }
    }
}
