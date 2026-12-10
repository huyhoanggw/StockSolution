using Microsoft.EntityFrameworkCore;
using StockSolution.Orchestration.Application.IRepositories;
using StockSolution.Orchestration.Domain.Entities;
using StockSolution.SharedLibrary.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSolution.Orchestration.Infrastructure.Repository
{
    public class OutboxMessageRepository : BaseRepositoryForSQL<OutBoxMessage>, IOutboxMessageRepository
    {
        private readonly DbContext _dbcontext;

        public OutboxMessageRepository(DbContext dbcontext) : base(dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public Task<T> AddOutboxMessage<T>(T message, string topic, CancellationToken cancellation) where T : class
        {
            var outboxMessage = new OutBoxMessage
            {
                Id = Guid.NewGuid(),
                Payload = System.Text.Json.JsonSerializer.Serialize(message),
                Type = topic,
                CreatedAt = DateTime.UtcNow
            };
            _dbcontext.Set<OutBoxMessage>().Add(outboxMessage);
            return Task.FromResult(message);
        }
    }
}
