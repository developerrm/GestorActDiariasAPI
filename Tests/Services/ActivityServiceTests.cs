using Xunit;
using Moq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using GestorActDiariasAPI.Services;
using GestorActDiariasAPI.Models;
using GestorActDiariasAPI.Data;

namespace GestorActDiariasAPI.Tests.Services
{
    public class ActivityServiceTests
    {
        private AppDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        private IActivityService CreateActivityService(AppDbContext context)
        {
            var mockLogger = new Mock<ILogger<ActivityService>>();
            return new ActivityService(context, mockLogger.Object);
        }

        [Fact]
        public async Task GetAllActivitiesAsync_ShouldReturnAllActivities()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var activities = new List<Activity>
            {
                new Activity { Id = 1, ActivityDate = DateTime.UtcNow, Description = "Actividad 1" },
                new Activity { Id = 2, ActivityDate = DateTime.UtcNow.AddDays(-1), Description = "Actividad 2" },
                new Activity { Id = 3, ActivityDate = DateTime.UtcNow.AddDays(-2), Description = "Actividad 3" }
            };

            context.Activities.AddRange(activities);
            await context.SaveChangesAsync();

            var service = CreateActivityService(context);

            // Act
            var result = await service.GetAllActivitiesAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Count);
            Assert.Equal(1, result[0].Id);
        }

        [Fact]
        public async Task GetAllActivitiesAsync_ShouldReturnEmptyList_WhenNoActivities()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var service = CreateActivityService(context);

            // Act
            var result = await service.GetAllActivitiesAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAllActivitiesAsync_ShouldReturnActivitiesOrderedByDateDescending()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var date1 = DateTime.UtcNow;
            var date2 = DateTime.UtcNow.AddDays(-1);
            var date3 = DateTime.UtcNow.AddDays(-2);

            var activities = new List<Activity>
            {
                new Activity { ActivityDate = date3, Description = "Actividad 3" },
                new Activity { ActivityDate = date1, Description = "Actividad 1" },
                new Activity { ActivityDate = date2, Description = "Actividad 2" }
            };

            context.Activities.AddRange(activities);
            await context.SaveChangesAsync();

            var service = CreateActivityService(context);

            // Act
            var result = await service.GetAllActivitiesAsync();

            // Assert
            Assert.Equal(3, result.Count);
            Assert.True(result[0].ActivityDate >= result[1].ActivityDate);
            Assert.True(result[1].ActivityDate >= result[2].ActivityDate);
        }

        [Fact]
        public async Task GetActivitiesByDateAsync_ShouldReturnActivitiesForSpecificDate()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var targetDate = new DateTime(2025, 12, 15);

            var activities = new List<Activity>
            {
                new Activity { ActivityDate = targetDate, Description = "Actividad 1" },
                new Activity { ActivityDate = targetDate.AddHours(2), Description = "Actividad 2" },
                new Activity { ActivityDate = targetDate.AddDays(1), Description = "Actividad 3" }
            };

            context.Activities.AddRange(activities);
            await context.SaveChangesAsync();

            var service = CreateActivityService(context);

            // Act
            var result = await service.GetActivitiesByDateAsync(targetDate);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.All(result, a => Assert.Equal(targetDate.Date, a.ActivityDate.Date));
        }

        [Fact]
        public async Task GetActivitiesByDateAsync_ShouldReturnEmptyList_WhenNoActivitiesForDate()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var targetDate = new DateTime(2025, 12, 15);

            var service = CreateActivityService(context);

            // Act
            var result = await service.GetActivitiesByDateAsync(targetDate);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetActivityByIdAsync_ShouldReturnActivity_WhenIdExists()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var activity = new Activity { Id = 1, ActivityDate = DateTime.UtcNow, Description = "Test Activity" };

            context.Activities.Add(activity);
            await context.SaveChangesAsync();

            var service = CreateActivityService(context);

            // Act
            var result = await service.GetActivityByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Test Activity", result.Description);
        }

        [Fact]
        public async Task GetActivityByIdAsync_ShouldReturnNull_WhenIdDoesNotExist()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var service = CreateActivityService(context);

            // Act
            var result = await service.GetActivityByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task CreateActivityAsync_ShouldCreateAndReturnActivity()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var newActivity = new Activity
            {
                ActivityDate = DateTime.UtcNow,
                Description = "Nueva actividad"
            };

            var service = CreateActivityService(context);

            // Act
            var result = await service.CreateActivityAsync(newActivity);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("Nueva actividad", result.Description);
            Assert.NotEqual(default, result.CreatedAt);
            Assert.NotEqual(default, result.UpdatedAt);
        }

        [Fact]
        public async Task CreateActivityAsync_ShouldPersistActivityInDatabase()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var newActivity = new Activity
            {
                ActivityDate = DateTime.UtcNow,
                Description = "Actividad persistente"
            };

            var service = CreateActivityService(context);

            // Act
            await service.CreateActivityAsync(newActivity);

            // Assert
            var savedActivity = await context.Activities.FirstOrDefaultAsync(a => a.Description == "Actividad persistente");
            Assert.NotNull(savedActivity);
            Assert.Equal("Actividad persistente", savedActivity.Description);
        }

        [Fact]
        public async Task UpdateActivityAsync_ShouldUpdateActivity_WhenIdExists()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var originalActivity = new Activity
            {
                Id = 1,
                ActivityDate = DateTime.UtcNow,
                Description = "Actividad original"
            };

            context.Activities.Add(originalActivity);
            await context.SaveChangesAsync();

            var updatedActivity = new Activity
            {
                ActivityDate = DateTime.UtcNow.AddDays(1),
                Description = "Actividad actualizada"
            };

            var service = CreateActivityService(context);

            // Act
            var result = await service.UpdateActivityAsync(1, updatedActivity);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Actividad actualizada", result.Description);
        }

        [Fact]
        public async Task UpdateActivityAsync_ShouldReturnNull_WhenIdDoesNotExist()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var updatedActivity = new Activity
            {
                ActivityDate = DateTime.UtcNow,
                Description = "No existe"
            };

            var service = CreateActivityService(context);

            // Act
            var result = await service.UpdateActivityAsync(999, updatedActivity);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task DeleteActivityAsync_ShouldDeleteActivity_WhenIdExists()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var activity = new Activity { Id = 1, ActivityDate = DateTime.UtcNow, Description = "Actividad a eliminar" };

            context.Activities.Add(activity);
            await context.SaveChangesAsync();

            var service = CreateActivityService(context);

            // Act
            var result = await service.DeleteActivityAsync(1);

            // Assert
            Assert.True(result);
            var deletedActivity = await context.Activities.FirstOrDefaultAsync(a => a.Id == 1);
            Assert.Null(deletedActivity);
        }

        [Fact]
        public async Task DeleteActivityAsync_ShouldReturnFalse_WhenIdDoesNotExist()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var service = CreateActivityService(context);

            // Act
            var result = await service.DeleteActivityAsync(999);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateActivityAsync_ShouldUpdateTimestamp()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var originalActivity = new Activity
            {
                Id = 1,
                ActivityDate = DateTime.UtcNow,
                Description = "Original"
            };

            context.Activities.Add(originalActivity);
            await context.SaveChangesAsync();

            var originalUpdatedAt = originalActivity.UpdatedAt;
            
            await Task.Delay(100);

            var updatedActivity = new Activity
            {
                ActivityDate = DateTime.UtcNow,
                Description = "Updated"
            };

            var service = CreateActivityService(context);

            // Act
            var result = await service.UpdateActivityAsync(1, updatedActivity);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.UpdatedAt > originalUpdatedAt);
        }
    }
}
