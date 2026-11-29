using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PlateformeKaypic.Models
{
    public class TTeamSeason
    {
        [Key]
        public int TsId { get; set; }

        [Required, StringLength(2)]
        public string TsStatus { get; set; } = "ac";

        [Required, StringLength(64)]
        public string TsChatKey { get; set; }

        [Required, StringLength(120)]
        public string TsName { get; set; }



        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // 🔒 Empêche la sérialisation en POST/PUT (évite JSON géant)
        [JsonIgnore]
        public ICollection<TMessagingPersona>? Personas { get; set; }

        [JsonIgnore]
        public ICollection<TMessagingChat>? Chats { get; set; }

        [JsonIgnore]
        public ICollection<TNews>? News { get; set; }

        [JsonIgnore]
        public ICollection<TMessagingMedia>? Medias { get; set; }

        [JsonIgnore]
        public ICollection<TMessagingChatPersonaMessage>? Messages { get; set; }

        [JsonIgnore]
        public ICollection<TEvent> Events { get; set; } = new List<TEvent>();
    }
}
