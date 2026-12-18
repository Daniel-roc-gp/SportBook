using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportBook.Core.Entities;

namespace SportBook.Infrastructure.Data.Configurations
{
    public class BloqueoCanchaConfiguration :
        IEntityTypeConfiguration<BloqueoCancha>
    {
        public void Configure(EntityTypeBuilder<BloqueoCancha> entity)
        {
            entity.Ignore(e => e.Id);

            entity.HasKey(e => e.IdBloqueo)
                .HasName("PRIMARY");

            entity.ToTable("bloqueo_cancha");

            entity.HasIndex(
                e => new { e.IdCancha, e.IdHorario, e.Fecha },
                "idx_bloqueo_cancha_fecha_horario");

            entity.Property(e => e.IdBloqueo)
                .HasColumnName("id_bloqueo");

            entity.Property(e => e.IdCancha)
                .HasColumnName("id_cancha");

            entity.Property(e => e.IdHorario)
                .HasColumnName("id_horario");

            entity.Property(e => e.Fecha)
                .HasColumnType("date")
                .HasColumnName("fecha");

            entity.Property(e => e.Motivo)
                .HasMaxLength(250)
                .IsRequired()
                .HasColumnName("motivo");

            entity.HasOne<Cancha>()
                .WithMany()
                .HasForeignKey(e => e.IdCancha)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_bloqueo_cancha_cancha");

            entity.HasOne<Horario>()
                .WithMany()
                .HasForeignKey(e => e.IdHorario)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_bloqueo_cancha_horario");
        }
    }
}