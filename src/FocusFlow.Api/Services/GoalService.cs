using FocusFlow.Api.Data;
using FocusFlow.Api.DTOs;
using FocusFlow.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FocusFlow.Api.Services {
    public interface IGoalService {
        Task<IReadOnlyList<GoalResponse>> GetGoalsAsync(long userId);
        Task<GoalResponse?> GetGoalByIdAsync(long id, long userId);
        Task<GoalResponse> CreateGoalAsync(CreateGoalRequest request, long userId);
        Task<GoalResponse?> UpdateGoalAsync(long id, UpdateGoalRequest request, long userId);
        Task<bool> DeleteGoalAsync(long id, long userId);
    }

    public class GoalService : IGoalService {
        private readonly AppDbContext _context;

        public GoalService(AppDbContext context) {
            _context = context;
        }

        public async Task<IReadOnlyList<GoalResponse>> GetGoalsAsync(long userId) {
            var goals = await _context.Goals
                .AsNoTracking()
                .Where(g => g.UserId == userId)
                .OrderByDescending(g => g.CreatedAt)
                .ThenBy(g => g.Id)
                .ToListAsync();

            return goals.Select(MapToResponse).ToList();
        }

        public async Task<GoalResponse?> GetGoalByIdAsync(long id, long userId) {
            var goal = await _context.Goals
                .AsNoTracking()
                .FirstOrDefaultAsync(g =>
                    g.Id == id && g.UserId == userId);

            return goal is null ? null : MapToResponse(goal);
        }

        public async Task<GoalResponse> CreateGoalAsync(
            CreateGoalRequest request,
            long userId) {
            if (string.IsNullOrWhiteSpace(request.Title)) {
                throw new ArgumentException("Goal title is required.");
            }

            var userExists = await _context.Users
                .AnyAsync(u => u.Id == userId);

            if (!userExists) {
                throw new InvalidOperationException(
                    "The authenticated user no longer exists.");
            }

            var now = DateTimeOffset.UtcNow;

            var goal = new Goal {
                Title = request.Title.Trim(),
                Description = request.Description?.Trim(),
                Status = request.Status ?? GoalStatus.Active,
                Deadline = request.Deadline,
                UserId = userId,
                CreatedAt = now,
                UpdatedAt = now
            };

            _context.Goals.Add(goal);
            await _context.SaveChangesAsync();

            return MapToResponse(goal);
        }

        public async Task<GoalResponse?> UpdateGoalAsync(
            long id,
            UpdateGoalRequest request,
            long userId) {
            var goal = await _context.Goals
                .FirstOrDefaultAsync(g =>
                    g.Id == id && g.UserId == userId);

            if (goal is null) {
                return null;
            }

            if (request.Title is not null) {
                if (string.IsNullOrWhiteSpace(request.Title)) {
                    throw new ArgumentException(
                        "Goal title cannot be empty.");
                }

                goal.Title = request.Title.Trim();
            }

            if (request.Description is not null) {
                goal.Description = request.Description.Trim();
            }

            if (request.Status.HasValue) {
                goal.Status = request.Status.Value;
            }

            if (request.Deadline.HasValue) {
                goal.Deadline = request.Deadline.Value;
            }

            goal.UpdatedAt = DateTimeOffset.UtcNow;

            await _context.SaveChangesAsync();

            return MapToResponse(goal);
        }

        public async Task<bool> DeleteGoalAsync(long id, long userId) {
            var goal = await _context.Goals
                .FirstOrDefaultAsync(g =>
                    g.Id == id && g.UserId == userId);

            if (goal is null) {
                return false;
            }

            _context.Goals.Remove(goal);
            await _context.SaveChangesAsync();

            return true;
        }

        private static GoalResponse MapToResponse(Goal goal) {
            return new GoalResponse {
                Id = goal.Id,
                Title = goal.Title,
                Description = goal.Description,
                Status = goal.Status,
                Deadline = goal.Deadline,
                CreatedAt = goal.CreatedAt,
                UpdatedAt = goal.UpdatedAt
            };
        }
    }
}
