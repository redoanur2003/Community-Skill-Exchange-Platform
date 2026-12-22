using Microsoft.EntityFrameworkCore;
using Skill_Platform.DAL.Model;
using Skill_Platform.DAL.Model.Admin;
using Skill_Platform.DAL.Model.Moderator;
using Skill_Platform.DAL.Model.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Skill_Platform.DAL.EF
{
    public class PlatformDbContext : DbContext
    {
        public PlatformDbContext(DbContextOptions<PlatformDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<UserProfile> userProfiles { get; set; }
        public DbSet<Skill> skills { get; set; }
        public DbSet<SkillCategory> skillCategories { get; set; }
        public DbSet<LearningRequest> learningRequests { get; set; }
        public DbSet<OfferSkill> offerSkills { get; set; }
        public DbSet<ExchangeRequest> exchangeRequests { get; set; }

        //moderator
        public DbSet<Feedback> feedbacks { get; set; }
        public DbSet<Report> reports { get; set; }
        public DbSet<ModeratorProfile> moderatorProfiles { get; set; }

        //For cascading

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //for fk relation
            // ExchangeRequest -> User (two relationships)
            modelBuilder.Entity<ExchangeRequest>()
                .HasOne(e => e.requester)
                .WithMany()
                .HasForeignKey(e => e.requesterId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ExchangeRequest>()
                .HasOne(e => e.recipient)
                .WithMany()
                .HasForeignKey(e => e.recipientId)
                .OnDelete(DeleteBehavior.Restrict);

            // ExchangeRequest -> Skill (two relationships)
            modelBuilder.Entity<ExchangeRequest>()
                .HasOne(e => e.lequestedSkill)
                .WithMany()
                .HasForeignKey(e => e.requestedSkillId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ExchangeRequest>()
                .HasOne(e => e.OfferedSkill)
                .WithMany()
                .HasForeignKey(e => e.offeredSkillId)
                .OnDelete(DeleteBehavior.Restrict);


            //for cascading
            foreach (var fk in modelBuilder.Model.GetEntityTypes()
                         .SelectMany(e => e.GetForeignKeys())
                         .Where(fk => !fk.IsOwnership && fk.DeleteBehavior == DeleteBehavior.Cascade))
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
    }
}
