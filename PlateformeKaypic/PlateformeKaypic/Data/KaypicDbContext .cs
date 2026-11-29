using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PlateformeKaypic.Models;

namespace PlateformeKaypic.Data
{
    public class KaypicDbContext : IdentityDbContext<Users>
    {
        public KaypicDbContext(DbContextOptions<KaypicDbContext> options) : base(options) { }
        public DbSet<MembershipEntity> Memberships { get; set; }
        public DbSet<TTeamSeason> TeamSeasons { get; set; }
        public DbSet<TPlayer> Players { get; set; }
        public DbSet<TTeamManager> TeamManagers { get; set; }
        public DbSet<TMessagingPersona> MessagingPersonas { get; set; }
        public DbSet<TMessagingChat> MessagingChats { get; set; }
        public DbSet<TMessagingChatPersona> MessagingChatPersonas { get; set; }
        public DbSet<TMessagingChatPersonaMessage> MessagingChatPersonaMessages { get; set; }
        public DbSet<TMessagingMedia> MessagingMedias { get; set; }
        public DbSet<TNews> News { get; set; }
        public DbSet<TEvent> TEvents { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================
            // TeamSeason
            // =========================
            modelBuilder.Entity<TTeamSeason>()
                .HasMany(ts => ts.Personas)
                .WithOne(p => p.TeamSeason)
                .HasForeignKey(p => p.TsId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TTeamSeason>()
                .HasMany(ts => ts.Chats)
                .WithOne(c => c.TeamSeason)
                .HasForeignKey(c => c.TsId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TTeamSeason>()
                .HasMany(ts => ts.News)
                .WithOne(n => n.TeamSeason)
                .HasForeignKey(n => n.TsId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TTeamSeason>()
                .HasMany(ts => ts.Medias)
                .WithOne(m => m.TeamSeason)
                .HasForeignKey(m => m.TsId)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // Player → Persona (indirect via email, pas de FK direct)
            // =========================
            modelBuilder.Entity<TPlayer>()
                .Property(p => p.PlayerEmail)
                .IsRequired(false);

            modelBuilder.Entity<TPlayer>()
                .Property(p => p.PlayerGuardianEmail)
                .IsRequired(false);

            // =========================
            // TeamManager → Persona (indirect via email, pas de FK direct)
            // =========================
            modelBuilder.Entity<TTeamManager>()
                .HasIndex(tm => tm.TmEmail)
                .IsUnique();

            // =========================
            // MessagingPersona
            // =========================
            modelBuilder.Entity<TMessagingPersona>()
                .HasOne(p => p.TeamSeason)
                .WithMany(ts => ts.Personas)
                .HasForeignKey(p => p.TsId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TMessagingPersona>()
                .HasMany(p => p.CreatedChats)
                .WithOne(c => c.Creator)
                .HasForeignKey(c => c.CreatedByMpId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TMessagingPersona>()
                .HasMany(p => p.ChatPersonas)
                .WithOne(cp => cp.Persona)
                .HasForeignKey(cp => cp.MpId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TMessagingPersona>()
                .HasMany(p => p.AuthoredNews)
                .WithOne(n => n.Author)
                .HasForeignKey(n => n.NewsAuthorMpId)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // MessagingChat
            // =========================
            modelBuilder.Entity<TMessagingChat>()
                .HasOne(c => c.TeamSeason)
                .WithMany(ts => ts.Chats)
                .HasForeignKey(c => c.TsId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TMessagingChat>()
                .HasOne(c => c.Creator)
                .WithMany(p => p.CreatedChats)
                .HasForeignKey(c => c.CreatedByMpId)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // MessagingChatPersona
            // =========================
            modelBuilder.Entity<TMessagingChatPersona>()
                .HasOne(cp => cp.Chat)
                .WithMany(c => c.ChatPersonas)
                .HasForeignKey(cp => cp.McId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TMessagingChatPersona>()
                .HasOne(cp => cp.Persona)
                .WithMany(p => p.ChatPersonas)
                .HasForeignKey(cp => cp.MpId)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // MessagingChatPersonaMessage
            // =========================
            modelBuilder.Entity<TMessagingChatPersonaMessage>()
                .HasOne(m => m.ChatPersona)
                .WithMany(cp => cp.Messages)
                .HasForeignKey(m => m.McrId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TMessagingChatPersonaMessage>()
                .HasOne(m => m.TeamSeason)
                .WithMany(ts => ts.Messages)
                .HasForeignKey(m => m.TsId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TMessagingChatPersonaMessage>()
                .HasOne<TMessagingChatPersonaMessage>()
                .WithMany()
                .HasForeignKey(m => m.ReplyToId)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // MessagingMedia
            // =========================
            modelBuilder.Entity<TMessagingMedia>()
                .HasOne(m => m.Chat)
                .WithMany(c => c.Medias)
                .HasForeignKey(m => m.McId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TMessagingMedia>()
                .HasOne(m => m.TeamSeason)
                .WithMany(ts => ts.Medias)
                .HasForeignKey(m => m.TsId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TMessagingMedia>()
                .HasOne(m => m.Persona)
                .WithMany(p => p.Medias)
                .HasForeignKey(m => m.CreatedByMpId)
                .OnDelete(DeleteBehavior.Restrict);


            // =========================
            // News
            // =========================
            modelBuilder.Entity<TNews>()
                .HasOne(n => n.TeamSeason)
                .WithMany(ts => ts.News)
                .HasForeignKey(n => n.TsId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TNews>()
                .HasOne(n => n.Author)
                .WithMany(p => p.AuthoredNews)
                .HasForeignKey(n => n.NewsAuthorMpId)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================
            // Events
            // =========================
            modelBuilder.Entity<TEvent>()
                .HasOne(e => e.TeamSeason)
                .WithMany(ts => ts.Events)
                .HasForeignKey(e => e.TsId)
                .OnDelete(DeleteBehavior.Restrict);
            //Memberships
            modelBuilder.Entity<Users>()
        .HasOne(u => u.Membership)
        .WithMany(m => m.Users)
        .HasForeignKey(u => u.MembershipId)
        .OnDelete(DeleteBehavior.SetNull);
        }

    }
    }

