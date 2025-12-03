using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Text.Json;
using FluxoCaixa.OCDS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using FluxoCaixa.OCDS.Application.Security;
using FluxoCaixa.OCDS.Domain.Interfaces.Commons;

namespace FluxoCaixa.OCDS.Application.Auditing
{
    public class AuditInterceptor(ICurrentUserService currentUserService) : SaveChangesInterceptor
    {
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            var context = eventData.Context;
            if (context == null) return base.SavingChangesAsync(eventData, result, cancellationToken);

            var currentUser = currentUserService.GetCurrentUser();
            var now = DateTime.UtcNow;

            var entries = context.ChangeTracker.Entries<IAuditableEntity>()
            .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .ToList();

            foreach (var entry in entries)
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = now;
                        entry.Entity.CreatedBy = currentUser;
                        AddLog(context, entry.Entity, "Created", currentUser, null, entry.Entity);
                        break;

                    case EntityState.Modified:
                        entry.Entity.UpdatedAt = now;
                        entry.Entity.UpdatedBy = currentUser;
                        AddLog(context, entry.Entity, "Updated", currentUser, entry.OriginalValues.ToObject(), entry.CurrentValues.ToObject());
                        break;

                    case EntityState.Deleted:
                        AddLog(context, entry.Entity, "Deleted", currentUser, entry.OriginalValues.ToObject(), null);
                        break;
                }
            }

            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private static void AddLog(DbContext context, object entity, string action, string currentUser, object? oldValue, object? newValue)
        {
            if (entity is Transaction transaction)
            {
                context.Set<TransactionLog>().Add(new TransactionLog
                {
                    TransactionId = transaction.Id,
                    Action = action,
                    ChangedBy = currentUser,
                    ChangedAt = DateTime.UtcNow,
                    OldValue = oldValue != null ? JsonSerializer.Serialize(oldValue) : null,
                    NewValue = newValue != null ? JsonSerializer.Serialize(newValue) : null
                });
            }
        }
    }
}