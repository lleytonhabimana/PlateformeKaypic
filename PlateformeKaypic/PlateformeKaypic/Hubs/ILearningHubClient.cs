using System.Collections.Generic;
using System.Threading.Tasks;

namespace PlateformeKaypic.Hubs
{
    // Interface SignalR fortement typée — Dini Ahamada style
    public interface ILearningHubClient
    {
        // Méthode pour recevoir un message texte
        Task ReceiveMessage(string message);

        // Méthode pour recevoir des notifications système
        Task Notify(string notification);

        // Méthode pour recevoir la liste des utilisateurs d’un groupe
        Task ReceiveGroupUsers(string groupName, List<string> users);
    }
}
