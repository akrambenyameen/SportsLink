using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SmartShelf.Core.Entities;
using static System.Formats.Asn1.AsnWriter;

namespace SmartShelf.Repository.Data.Context
{
    public class ApplicationDbContext:DbContext
    {
        private readonly IConfiguration configuration;

        public ApplicationDbContext(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            optionsBuilder.UseSqlServer(configuration["ConnectionStrings:DefaultConnection"]);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());  
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<Coach> Coaches { get; set; }
        public DbSet<Academy> Academies { get; set; }
        public DbSet<Scout> Scouts { get; set; }
        public DbSet<Sport> Sports { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<JoinRequest> JoinRequests { get; set; }
        public DbSet<Membership> Memberships { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Media> Media { get; set; }
        public DbSet<PlayerSport> PlayerSports { get; set; }
        public DbSet<CoachSport> CoachSports { get; set; }
        public DbSet<AcademySport> AcademySports { get; set; }
        public DbSet<ScoutPlayer> ScoutPlayers { get; set; }
    }
}
