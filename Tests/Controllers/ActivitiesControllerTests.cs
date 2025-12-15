using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using GestorActDiariasAPI.Controllers;
using GestorActDiariasAPI.Services;
using GestorActDiariasAPI.Models;

namespace GestorActDiariasAPI.Tests.Controllers
{
    public class ActivitiesControllerTests
    {
        private Mock<IActivityService> CreateMockActivityService()
        {
            return new Mock<IActivityService>();
        }

        private Mock<ILogger<ActivitiesController>> CreateMockLogger()
        {
            return new Mock<ILogger<ActivitiesController>>();
        }

        [Fact]
        public void HealthCheck_ShouldReturnOk()
        {
            // Arrange
            var mockService = CreateMockActivityService();
            var mockLogger = CreateMockLogger();
            var controller = new ActivitiesController(mockService.Object, mockLogger.Object);

            // Act
            var result = controller.HealthCheck();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);
        }

        [Fact]
        public async Task GetAllActivities_ShouldReturnOk_WithActivities()
        {
            // Arrange
            var activities = new List<Activity>
            {
                new Activity { Id = 1, ActivityDate = DateTime.UtcNow, Description = "Actividad 1" },
                new Activity { Id = 2, ActivityDate = DateTime.UtcNow, Description = "Actividad 2" }
            };

            var mockService = CreateMockActivityService();
            mockService.Setup(s => s.GetAllActivitiesAsync()).ReturnsAsync(activities);

            var mockLogger = CreateMockLogger();
            var controller = new ActivitiesController(mockService.Object, mockLogger.Object);

            // Act
            var result = await controller.GetAllActivities();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedActivities = Assert.IsType<List<Activity>>(okResult.Value);
            Assert.Equal(2, returnedActivities.Count);
            mockService.Verify(s => s.GetAllActivitiesAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAllActivities_ShouldReturnInternalServerError_OnException()
        {
            // Arrange
            var mockService = CreateMockActivityService();
            mockService.Setup(s => s.GetAllActivitiesAsync()).ThrowsAsync(new Exception("DB Error"));

            var mockLogger = CreateMockLogger();
            var controller = new ActivitiesController(mockService.Object, mockLogger.Object);

            // Act
            var result = await controller.GetAllActivities();

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(500, statusCodeResult.StatusCode);
        }

        [Fact]
        public async Task GetActivitiesByDate_ShouldReturnOk_WithValidDate()
        {
            // Arrange
            var targetDate = new DateTime(2025, 12, 15);
            var activities = new List<Activity>
            {
                new Activity { Id = 1, ActivityDate = targetDate, Description = "Actividad 1" }
            };

            var mockService = CreateMockActivityService();
            mockService.Setup(s => s.GetActivitiesByDateAsync(It.IsAny<DateTime>())).ReturnsAsync(activities);

            var mockLogger = CreateMockLogger();
            var controller = new ActivitiesController(mockService.Object, mockLogger.Object);

            // Act
            var result = await controller.GetActivitiesByDate("2025-12-15");

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedActivities = Assert.IsType<List<Activity>>(okResult.Value);
            Assert.Single(returnedActivities);
        }

        [Fact]
        public async Task GetActivitiesByDate_ShouldReturnBadRequest_WithInvalidDate()
        {
            // Arrange
            var mockService = CreateMockActivityService();
            var mockLogger = CreateMockLogger();
            var controller = new ActivitiesController(mockService.Object, mockLogger.Object);

            // Act
            var result = await controller.GetActivitiesByDate("invalid-date");

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal(400, badRequestResult.StatusCode);
        }

        [Fact]
        public async Task GetActivitiesByDate_ShouldReturnInternalServerError_OnException()
        {
            // Arrange
            var mockService = CreateMockActivityService();
            mockService.Setup(s => s.GetActivitiesByDateAsync(It.IsAny<DateTime>())).ThrowsAsync(new Exception("DB Error"));

            var mockLogger = CreateMockLogger();
            var controller = new ActivitiesController(mockService.Object, mockLogger.Object);

            // Act
            var result = await controller.GetActivitiesByDate("2025-12-15");

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(500, statusCodeResult.StatusCode);
        }

        [Fact]
        public async Task GetActivityById_ShouldReturnOk_WhenActivityExists()
        {
            // Arrange
            var activity = new Activity { Id = 1, ActivityDate = DateTime.UtcNow, Description = "Test Activity" };

            var mockService = CreateMockActivityService();
            mockService.Setup(s => s.GetActivityByIdAsync(1)).ReturnsAsync(activity);

            var mockLogger = CreateMockLogger();
            var controller = new ActivitiesController(mockService.Object, mockLogger.Object);

            // Act
            var result = await controller.GetActivityById(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedActivity = Assert.IsType<Activity>(okResult.Value);
            Assert.Equal(1, returnedActivity.Id);
            Assert.Equal("Test Activity", returnedActivity.Description);
        }

        [Fact]
        public async Task GetActivityById_ShouldReturnNotFound_WhenActivityDoesNotExist()
        {
            // Arrange
            var mockService = CreateMockActivityService();
            mockService.Setup(s => s.GetActivityByIdAsync(It.IsAny<int>())).ReturnsAsync((Activity?)null);

            var mockLogger = CreateMockLogger();
            var controller = new ActivitiesController(mockService.Object, mockLogger.Object);

            // Act
            var result = await controller.GetActivityById(999);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
            Assert.Equal(404, notFoundResult.StatusCode);
        }

        [Fact]
        public async Task GetActivityById_ShouldReturnInternalServerError_OnException()
        {
            // Arrange
            var mockService = CreateMockActivityService();
            mockService.Setup(s => s.GetActivityByIdAsync(It.IsAny<int>())).ThrowsAsync(new Exception("DB Error"));

            var mockLogger = CreateMockLogger();
            var controller = new ActivitiesController(mockService.Object, mockLogger.Object);

            // Act
            var result = await controller.GetActivityById(1);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(500, statusCodeResult.StatusCode);
        }

        [Fact]
        public async Task CreateActivity_ShouldReturnCreatedAtAction_WithValidData()
        {
            // Arrange
            var newActivity = new Activity
            {
                ActivityDate = DateTime.UtcNow,
                Description = "Nueva actividad"
            };

            var createdActivity = new Activity
            {
                Id = 1,
                ActivityDate = newActivity.ActivityDate,
                Description = newActivity.Description
            };

            var mockService = CreateMockActivityService();
            mockService.Setup(s => s.CreateActivityAsync(It.IsAny<Activity>())).ReturnsAsync(createdActivity);

            var mockLogger = CreateMockLogger();
            var controller = new ActivitiesController(mockService.Object, mockLogger.Object);

            // Act
            var result = await controller.CreateActivity(newActivity);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(ActivitiesController.GetActivityById), createdResult.ActionName);
            Assert.Equal(1, ((Activity)createdResult.Value!).Id);
        }

        [Fact]
        public async Task CreateActivity_ShouldReturnBadRequest_WhenDescriptionIsEmpty()
        {
            // Arrange
            var newActivity = new Activity
            {
                ActivityDate = DateTime.UtcNow,
                Description = ""
            };

            var mockService = CreateMockActivityService();
            var mockLogger = CreateMockLogger();
            var controller = new ActivitiesController(mockService.Object, mockLogger.Object);

            // Act
            var result = await controller.CreateActivity(newActivity);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal(400, badRequestResult.StatusCode);
        }

        [Fact]
        public async Task CreateActivity_ShouldReturnInternalServerError_OnException()
        {
            // Arrange
            var newActivity = new Activity
            {
                ActivityDate = DateTime.UtcNow,
                Description = "Nueva actividad"
            };

            var mockService = CreateMockActivityService();
            mockService.Setup(s => s.CreateActivityAsync(It.IsAny<Activity>())).ThrowsAsync(new Exception("DB Error"));

            var mockLogger = CreateMockLogger();
            var controller = new ActivitiesController(mockService.Object, mockLogger.Object);

            // Act
            var result = await controller.CreateActivity(newActivity);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(500, statusCodeResult.StatusCode);
        }

        [Fact]
        public async Task UpdateActivity_ShouldReturnOk_WhenActivityExists()
        {
            // Arrange
            var updatedActivity = new Activity
            {
                ActivityDate = DateTime.UtcNow,
                Description = "Actividad actualizada"
            };

            var activity = new Activity
            {
                Id = 1,
                ActivityDate = updatedActivity.ActivityDate,
                Description = updatedActivity.Description
            };

            var mockService = CreateMockActivityService();
            mockService.Setup(s => s.UpdateActivityAsync(1, It.IsAny<Activity>())).ReturnsAsync(activity);

            var mockLogger = CreateMockLogger();
            var controller = new ActivitiesController(mockService.Object, mockLogger.Object);

            // Act
            var result = await controller.UpdateActivity(1, updatedActivity);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedActivity = Assert.IsType<Activity>(okResult.Value);
            Assert.Equal(1, returnedActivity.Id);
            Assert.Equal("Actividad actualizada", returnedActivity.Description);
        }

        [Fact]
        public async Task UpdateActivity_ShouldReturnNotFound_WhenActivityDoesNotExist()
        {
            // Arrange
            var updatedActivity = new Activity
            {
                ActivityDate = DateTime.UtcNow,
                Description = "No existe"
            };

            var mockService = CreateMockActivityService();
            mockService.Setup(s => s.UpdateActivityAsync(It.IsAny<int>(), It.IsAny<Activity>())).ReturnsAsync((Activity?)null);

            var mockLogger = CreateMockLogger();
            var controller = new ActivitiesController(mockService.Object, mockLogger.Object);

            // Act
            var result = await controller.UpdateActivity(999, updatedActivity);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
            Assert.Equal(404, notFoundResult.StatusCode);
        }

        [Fact]
        public async Task UpdateActivity_ShouldReturnBadRequest_WhenDescriptionIsEmpty()
        {
            // Arrange
            var updatedActivity = new Activity
            {
                ActivityDate = DateTime.UtcNow,
                Description = ""
            };

            var mockService = CreateMockActivityService();
            var mockLogger = CreateMockLogger();
            var controller = new ActivitiesController(mockService.Object, mockLogger.Object);

            // Act
            var result = await controller.UpdateActivity(1, updatedActivity);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal(400, badRequestResult.StatusCode);
        }

        [Fact]
        public async Task UpdateActivity_ShouldReturnInternalServerError_OnException()
        {
            // Arrange
            var updatedActivity = new Activity
            {
                ActivityDate = DateTime.UtcNow,
                Description = "Update"
            };

            var mockService = CreateMockActivityService();
            mockService.Setup(s => s.UpdateActivityAsync(It.IsAny<int>(), It.IsAny<Activity>())).ThrowsAsync(new Exception("DB Error"));

            var mockLogger = CreateMockLogger();
            var controller = new ActivitiesController(mockService.Object, mockLogger.Object);

            // Act
            var result = await controller.UpdateActivity(1, updatedActivity);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(500, statusCodeResult.StatusCode);
        }

        [Fact]
        public async Task DeleteActivity_ShouldReturnOk_WhenActivityExists()
        {
            // Arrange
            var mockService = CreateMockActivityService();
            mockService.Setup(s => s.DeleteActivityAsync(1)).ReturnsAsync(true);

            var mockLogger = CreateMockLogger();
            var controller = new ActivitiesController(mockService.Object, mockLogger.Object);

            // Act
            var result = await controller.DeleteActivity(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);
        }

        [Fact]
        public async Task DeleteActivity_ShouldReturnNotFound_WhenActivityDoesNotExist()
        {
            // Arrange
            var mockService = CreateMockActivityService();
            mockService.Setup(s => s.DeleteActivityAsync(It.IsAny<int>())).ReturnsAsync(false);

            var mockLogger = CreateMockLogger();
            var controller = new ActivitiesController(mockService.Object, mockLogger.Object);

            // Act
            var result = await controller.DeleteActivity(999);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal(404, notFoundResult.StatusCode);
        }

        [Fact]
        public async Task DeleteActivity_ShouldReturnInternalServerError_OnException()
        {
            // Arrange
            var mockService = CreateMockActivityService();
            mockService.Setup(s => s.DeleteActivityAsync(It.IsAny<int>())).ThrowsAsync(new Exception("DB Error"));

            var mockLogger = CreateMockLogger();
            var controller = new ActivitiesController(mockService.Object, mockLogger.Object);

            // Act
            var result = await controller.DeleteActivity(1);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
        }

        [Fact]
        public async Task CreateActivity_ShouldCallServiceOnce()
        {
            // Arrange
            var newActivity = new Activity
            {
                ActivityDate = DateTime.UtcNow,
                Description = "Test Activity"
            };

            var createdActivity = new Activity { Id = 1, ActivityDate = DateTime.UtcNow, Description = "Test Activity" };

            var mockService = CreateMockActivityService();
            mockService.Setup(s => s.CreateActivityAsync(It.IsAny<Activity>())).ReturnsAsync(createdActivity);

            var mockLogger = CreateMockLogger();
            var controller = new ActivitiesController(mockService.Object, mockLogger.Object);

            // Act
            await controller.CreateActivity(newActivity);

            // Assert
            mockService.Verify(s => s.CreateActivityAsync(It.IsAny<Activity>()), Times.Once);
        }

        [Fact]
        public async Task UpdateActivity_ShouldCallServiceWithCorrectId()
        {
            // Arrange
            var activityId = 1;
            var updatedActivity = new Activity
            {
                ActivityDate = DateTime.UtcNow,
                Description = "Updated"
            };

            var activity = new Activity { Id = activityId, ActivityDate = DateTime.UtcNow, Description = "Updated" };

            var mockService = CreateMockActivityService();
            mockService.Setup(s => s.UpdateActivityAsync(activityId, It.IsAny<Activity>())).ReturnsAsync(activity);

            var mockLogger = CreateMockLogger();
            var controller = new ActivitiesController(mockService.Object, mockLogger.Object);

            // Act
            await controller.UpdateActivity(activityId, updatedActivity);

            // Assert
            mockService.Verify(s => s.UpdateActivityAsync(activityId, It.IsAny<Activity>()), Times.Once);
        }

        [Fact]
        public async Task DeleteActivity_ShouldCallServiceWithCorrectId()
        {
            // Arrange
            var activityId = 1;
            var mockService = CreateMockActivityService();
            mockService.Setup(s => s.DeleteActivityAsync(activityId)).ReturnsAsync(true);

            var mockLogger = CreateMockLogger();
            var controller = new ActivitiesController(mockService.Object, mockLogger.Object);

            // Act
            await controller.DeleteActivity(activityId);

            // Assert
            mockService.Verify(s => s.DeleteActivityAsync(activityId), Times.Once);
        }
    }
}
