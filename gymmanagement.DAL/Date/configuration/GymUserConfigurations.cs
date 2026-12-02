using gymmanagement.DAL.Date.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymmanagement.DAL.Date.configuration
{
    internal class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name).HasMaxLength(maxLength: 50)
                .HasColumnType("varchar");

            builder.Property(x => x.Email).HasMaxLength(maxLength: 100)
               .HasColumnType("varchar");

            builder.HasIndex(x => x.Email).IsUnique();

            builder.HasIndex(x => x.Phone).IsUnique();

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint(name: "EmailCheck", sql: " Email like'_%@_%._%'");
                tb.HasCheckConstraint(name: "phoneCheck", sql: "phone like '010% ' or  phone like '011%'or  phone like '012%'");

            });

            builder.OwnsOne(x => x.Adress, a =>
            {
                a.Property(x => x.Street).HasColumnName(name: " Street").HasColumnType(typeName: "varchar").HasMaxLength(maxLength: 30);
                a.Property(x => x.City).HasColumnName(name: " City").HasColumnType(typeName: "varchar").HasMaxLength(maxLength: 30);

            });
            
            
        }
    }
}
