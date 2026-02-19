using TrainingManagement.Application.Abstractions;
using TrainingManagement.Application.Models;
using TrainingManagement.Application.Services;
using TrainingManagement.Domain.Entities;
using Xunit;

namespace TrainingManagement.Tests;

public sealed class TrainingServiceTests
{
    [Fact]
    public async Task Create_should_throw_when_end_before_start()
    {
        var repo = new InMemoryTrainingRepository();
        var svc = new TrainingService(repo);

        var req = new CreateTrainingRequest(
            Name: "Test Training",
            Url: "https://example.com",
            Mode: TrainingMode.Virtual,
            Platform: "Test",
            ExpectedStartDate: new DateTime(2026, 2, 10),
            ExpectedEndDate: new DateTime(2026, 2, 1)
        );

        await Assert.ThrowsAsync<ArgumentException>(() => svc.CreateAsync(req, CancellationToken.None));
    }

    private sealed class InMemoryTrainingRepository : ITrainingRepository
    {
        private readonly List<Training> _items = new();

        public Task<List<Training>> GetAllAsync(CancellationToken ct) => Task.FromResult(_items.ToList());

        public Task<Training?> GetByIdAsync(Guid id, CancellationToken ct) =>
            Task.FromResult(_items.FirstOrDefault(t => t.Id == id));

        public Task<Training> AddAsync(Training training, CancellationToken ct)
        {
            _items.Add(training);
            return Task.FromResult(training);
        }

        public Task UpdateAsync(Training training, CancellationToken ct) => Task.CompletedTask;

        public Task DeleteAsync(Training training, CancellationToken ct)
        {
            _items.Remove(training);
            return Task.CompletedTask;
        }
    }
}

