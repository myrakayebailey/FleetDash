using NUnit.Framework;
using FleetDash.ApiTests.Helpers;
using FleetDash.ApiTests.Models;
using System.Net;

namespace FleetDash.ApiTests
{
    
    /// Test class for the Fleet API endpoints.
    [TestFixture]
    [Category("API")]
    public class FleetApiTests
    {
        private ApiClient _apiClient;

        [SetUp]
        public void Setup()
        {
            _apiClient = new ApiClient();
        }

        // ================================================================
        // TEST 1: GET /api/fleet
        // ================================================================

        [Test]
        public async Task GetFleet_ShouldReturnAllVehicles()
        {
            // ARRANGE: The API is running and has seeded data

            // ACT: Call the API
            var response = await _apiClient.GetAllVehiclesAsync();

            // ASSERT: Verify the response is correct
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), 
                "API should return 200 OK");
            Assert.That(response.Data, Is.Not.Null, 
                "Response data should not be null");
            Assert.That(response.Data.Count, Is.GreaterThan(0), 
                "Should return at least one vehicle");
        }

        // ================================================================
        // TEST 2: GET /api/fleet/{id}
        // ================================================================

        [Test]
        public async Task GetVehicleById_ValidId_ShouldReturnVehicle()
        {
            // ARRANGE: We know TRK-1001 exists (seeded data)
            string vehicleId = "TRK-1001";

            // ACT: Get the vehicle by ID
            var response = await _apiClient.GetVehicleByIdAsync(vehicleId);

            // ASSERT
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), 
                "API should return 200 OK");
            Assert.That(response.Data, Is.Not.Null, 
                "Vehicle should be returned");
            Assert.That(response.Data.Id, Is.EqualTo(vehicleId), 
                "ID should match the requested ID");
            Assert.That(response.Data.Destination, Is.Not.Empty, 
                "Destination should be populated");
        }

        [Test]
        public async Task GetVehicleById_InvalidId_ShouldReturn404()
        {
            // ARRANGE: Use an ID that doesn't exist
            string invalidId = "TRK-NONEXISTENT";

            // ACT: Try to get the vehicle
            var response = await _apiClient.GetVehicleByIdAsync(invalidId);

            // ASSERT
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound), 
                "API should return 404 Not Found");
        }

        // ================================================================
        // TEST 3: POST /api/fleet
        // ================================================================

        [Test]
        public async Task CreateVehicle_ValidData_ShouldReturnCreated()
        {
            // ARRANGE: Create a new vehicle with test data
            var newVehicle = new FleetVehicle
            {
                Id = $"TRK-TEST-{Guid.NewGuid().ToString().Substring(0, 8)}",
                Destination = "Test City",
                Route = "Test Route",
                Status = "in-transit",
                Latitude = 50,
                Longitude = 50,
                DriverName = "Test Driver",
                FuelLevel = 80
            };

            // ACT: Create the vehicle
            var response = await _apiClient.CreateVehicleAsync(newVehicle);

            // ASSERT: Verify the creation was successful
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created), 
                "API should return 201 Created");
            Assert.That(response.Data, Is.Not.Null, 
                "Created vehicle should be returned");
            Assert.That(response.Data.Id, Is.EqualTo(newVehicle.Id), 
                "ID should match the created vehicle");
            Assert.That(response.Data.Destination, Is.EqualTo("Test City"), 
                "Destination should match");

            // CLEANUP: Delete the test vehicle
            await _apiClient.DeleteVehicleAsync(newVehicle.Id);
        }

        // ================================================================
        // TEST 4: PUT /api/fleet/{id}
        // ================================================================

        [Test]
        public async Task UpdateVehicle_ValidData_ShouldUpdateVehicle()
        {
            // ARRANGE: Create a vehicle to update
            var newVehicle = new FleetVehicle
            {
                Id = $"TRK-UPDATE-{Guid.NewGuid().ToString().Substring(0, 8)}",
                Destination = "Original City",
                Route = "Original Route",
                Status = "idle",
                Latitude = 30,
                Longitude = 30,
                DriverName = "Original Driver",
                FuelLevel = 50
            };

            var createResponse = await _apiClient.CreateVehicleAsync(newVehicle);
            Assert.That(createResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created), 
                "Pre-condition: Vehicle creation should succeed");

            // ACT: Update the vehicle
            newVehicle.Destination = "Updated City";
            newVehicle.Status = "in-transit";
            newVehicle.FuelLevel = 100;

            var updateResponse = await _apiClient.UpdateVehicleAsync(newVehicle.Id, newVehicle);

            // ASSERT: Verify the update was successful
            Assert.That(updateResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), 
                "API should return 200 OK");
            Assert.That(updateResponse.Data, Is.Not.Null, 
                "Updated vehicle should be returned");
            Assert.That(updateResponse.Data.Destination, Is.EqualTo("Updated City"), 
                "Destination should be updated");
            Assert.That(updateResponse.Data.Status, Is.EqualTo("in-transit"), 
                "Status should be updated");
            Assert.That(updateResponse.Data.FuelLevel, Is.EqualTo(100), 
                "Fuel level should be updated");

            // CLEANUP: Delete the test vehicle
            await _apiClient.DeleteVehicleAsync(newVehicle.Id);
        }

        // ================================================================
        // TEST 5: DELETE /api/fleet/{id}
        // ================================================================

        [Test]
        public async Task DeleteVehicle_ExistingVehicle_ShouldRemoveIt()
        {
            // ARRANGE: Create a vehicle to delete
            var newVehicle = new FleetVehicle
            {
                Id = $"TRK-DELETE-{Guid.NewGuid().ToString().Substring(0, 8)}",
                Destination = "Delete City",
                Route = "Delete Route",
                Status = "idle",
                Latitude = 20,
                Longitude = 20,
                DriverName = "Delete Driver",
                FuelLevel = 60
            };

            var createResponse = await _apiClient.CreateVehicleAsync(newVehicle);
            Assert.That(createResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created), 
                "Pre-condition: Vehicle creation should succeed");

            // ACT: Delete the vehicle
            var deleteResponse = await _apiClient.DeleteVehicleAsync(newVehicle.Id);

            // ASSERT: Verify the deletion was successful
            Assert.That(deleteResponse.StatusCode, Is.EqualTo(HttpStatusCode.NoContent), 
                "API should return 204 No Content");

            // Verify the vehicle is gone
            var getResponse = await _apiClient.GetVehicleByIdAsync(newVehicle.Id);
            Assert.That(getResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound), 
                "Vehicle should no longer exist");
        }

        // ================================================================
        // TEST 6: GET /api/fleet/health
        // ================================================================

        [Test]
        public async Task HealthCheck_ShouldReturnHealthy()
        {
            // ACT: Call the health endpoint
            var response = await _apiClient.HealthCheckAsync();

            // ASSERT
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), 
                "Health check should return 200 OK");
            
            // Parse the JSON response to verify the status
            // This is a simplified check - we just want to see it returns something
            Assert.That(response.Content, Is.Not.Empty, 
                "Health check should return content");
        }
    }
}