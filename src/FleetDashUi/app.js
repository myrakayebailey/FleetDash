// ================================================================
// 1. CONFIGURATION
// ================================================================
// This is the ONLY line you need to change if your API moves
// Your API is running on port 5068
// ================================================================
const API_BASE_URL = 'http://localhost:5068/api';

// ================================================================
// 2. AUTHENTICATION
// ================================================================
// Hardcoded credentials for the demo
// In a real app, these would come from a secure source
// ================================================================
const validUsername = 'admin';
const validPassword = 'fleet123';

// ================================================================
// 3. DOM REFERENCES
// ================================================================
// These variables point to elements in index.html
// We use these to show/hide pages and update content
// ================================================================
const loginPage = document.getElementById('login-page');
const mainApp = document.getElementById('main-app');
const loginForm = document.getElementById('login-form');
const loginError = document.getElementById('login-error');
const logoutButton = document.getElementById('logout-button');
const currentUser = document.getElementById('current-user');

// ================================================================
// 4. LOGIN HANDLER
// ================================================================
// When the user submits the login form:
// 1. Check credentials
// 2. If valid: show dashboard and load fleet data
// 3. If invalid: show error message
// ================================================================
loginForm.addEventListener('submit', function(event) {
    // Prevent the browser from actually submitting the form
    event.preventDefault();

    // Get the values the user typed
    const username = document.getElementById('username').value;
    const password = document.getElementById('password').value;

    // Check if credentials match
    if (username === validUsername && password === validPassword) {
        // Hide login, show main app
        loginPage.style.display = 'none';
        mainApp.hidden = false;
        loginError.hidden = true;
        currentUser.textContent = 'Dispatcher';
        
        // ============================================================
        // THIS IS THE IMPORTANT PART:
        // Instead of using hardcoded data, we call the API!
        // ============================================================
        loadFleetData();
    } else {
        // Show error message
        loginError.hidden = false;
    }
});

// ================================================================
// 5. LOGOUT HANDLER
// ================================================================
// When the user clicks logout:
// 1. Show login page
// 2. Hide dashboard
// 3. Clear the password field for security
// ================================================================
logoutButton.addEventListener('click', function() {
    mainApp.hidden = true;
    loginPage.style.display = 'flex';
    document.getElementById('password').value = '';
});

// ================================================================
// 6. FLEET DATA - LOAD FROM API
// ================================================================
// This is where the magic happens!
// We fetch data from our .NET API instead of using hardcoded data.
// 
// HOW IT WORKS:
// 1. We call the API endpoint: /api/fleet
// 2. The API returns JSON with all vehicles
// 3. We store it in fleetData variable
// 4. We render vehicles and markers
// 5. If the API fails, we fall back to hardcoded data
// ================================================================

// This variable holds the fleet data from the API
let fleetData = [];

// This function loads data from the API
async function loadFleetData() {
    try {
        // Log what we're doing (helps with debugging)
        console.log(`📡 Fetching fleet data from: ${API_BASE_URL}/fleet`);
        
        // Call the API
        const response = await fetch(`${API_BASE_URL}/fleet`);
        
        // Check if the API call succeeded
        if (!response.ok) {
            throw new Error(`API error: ${response.status}`);
        }
        
        // Parse the JSON response
        fleetData = await response.json();
        console.log(`✅ Loaded ${fleetData.length} vehicles from API`);
        
        // Render the vehicles and markers on the map
        renderVehicles(fleetData);
        renderMarkers(fleetData);
        
    } catch (error) {
        // If the API fails (e.g., API not running), use fallback data
        console.error('❌ Failed to load fleet data:', error);
        console.log('📦 Using fallback (hardcoded) data');
        
        fleetData = getFallbackFleetData();
        renderVehicles(fleetData);
        renderMarkers(fleetData);
    }
}

// ================================================================
// 7. FALLBACK DATA (Hardcoded)
// ================================================================
// This is the original hardcoded data from your FleetDash.
// If the API is not running, we fall back to this.
// 
// This way, the dashboard always works - even without the API!
// ================================================================
function getFallbackFleetData() {
    return [
        { id: 'TRK-1001', destination: 'Chicago', route: 'I-55 North', status: 'in-transit', lat: 42, lng: 38 },
        { id: 'TRK-1002', destination: 'St. Louis', route: 'I-55 North', status: 'idle', lat: 58, lng: 45 },
        { id: 'TRK-1003', destination: 'Memphis', route: 'I-70 West', status: 'maintenance', lat: 30, lng: 60 },
        { id: 'TRK-1004', destination: 'Chicago', route: 'I-90 East', status: 'in-transit', lat: 70, lng: 25 },
        { id: 'TRK-1005', destination: 'St. Louis', route: 'I-90 East', status: 'idle', lat: 50, lng: 70 },
        { id: 'TRK-1006', destination: 'Memphis', route: 'I-70 West', status: 'in-transit', lat: 25, lng: 80 },
        { id: 'TRK-1007', destination: 'Chicago', route: 'I-55 North', status: 'maintenance', lat: 80, lng: 55 },
        { id: 'TRK-1008', destination: 'St. Louis', route: 'I-70 West', status: 'idle', lat: 15, lng: 20 }
    ];
}

// ================================================================
// 8. RENDER FUNCTIONS
// ================================================================
// These functions take the fleet data and display it:
// - renderVehicles: Creates cards in the right sidebar
// - renderMarkers: Creates colored dots on the map
// ================================================================

// Render vehicles in the right sidebar
function renderVehicles(vehicles) {
    const vehicleList = document.getElementById('vehicle-list');
    vehicleList.innerHTML = '';
    
    vehicles.forEach(function(vehicle) {
        const card = document.createElement('div');
        card.className = 'vehicle-card';
        card.setAttribute('data-id', vehicle.id);
        
        card.innerHTML = `
            <h4>${vehicle.id}</h4>
            <p>Destination: ${vehicle.destination}</p>
            <p>Route: ${vehicle.route}</p>
            <span class="status-badge status-${vehicle.status}">
                ${vehicle.status.replace('-', ' ')}
            </span>
        `;
        
        vehicleList.appendChild(card);
    });
}

function getVehicleLatitude(vehicle) {
    return vehicle.latitude ?? vehicle.Latitude ?? vehicle.lat ?? 0;
}

function getVehicleLongitude(vehicle) {
    return vehicle.longitude ?? vehicle.Longitude ?? vehicle.lng ?? 0;
}

// Render markers on the map
function renderMarkers(vehicles) {
    const mapMarkers = document.getElementById('map-markers');
    mapMarkers.innerHTML = '';
    
    vehicles.forEach(function(vehicle) {
        const marker = document.createElement('div');
        marker.className = `map-marker marker-${vehicle.status}`;
        marker.style.left = getVehicleLongitude(vehicle) + '%';
        marker.style.top = getVehicleLatitude(vehicle) + '%';
        marker.setAttribute('data-id', vehicle.id);
        
        mapMarkers.appendChild(marker);
    });
}

// ================================================================
// 9. FILTERS
// ================================================================
// When the user selects a filter (status, route, destination):
// 1. Read the selected values
// 2. Filter the fleetData array
// 3. Re-render with the filtered data
// ================================================================

const statusFilter = document.getElementById('filter-status');
const routeFilter = document.getElementById('filter-route');
const destinationFilter = document.getElementById('filter-destination');

function applyFilters() {
    const selectedStatus = statusFilter.value;
    const selectedRoute = routeFilter.value;
    const selectedDestination = destinationFilter.value;
    
    const filteredFleet = fleetData.filter(function(vehicle) {
        const matchesStatus = selectedStatus === 'all' || vehicle.status === selectedStatus;
        const matchesRoute = selectedRoute === 'all' || vehicle.route === selectedRoute;
        const matchesDestination = selectedDestination === 'all' || vehicle.destination === selectedDestination;
        return matchesStatus && matchesRoute && matchesDestination;
    });
    
    renderVehicles(filteredFleet);
    renderMarkers(filteredFleet);
}

statusFilter.addEventListener('change', applyFilters);
routeFilter.addEventListener('change', applyFilters);
destinationFilter.addEventListener('change', applyFilters);

// ================================================================
// 10. VEHICLE HIGHLIGHTING
// ================================================================
// When the user clicks a vehicle card:
// 1. Find the matching marker on the map
// 2. Add a highlight class to it
// ================================================================

function highlightVehicle(vehicleId) {
    const allMarkers = document.querySelectorAll('.map-marker');
    allMarkers.forEach(function(marker) {
        marker.classList.remove('highlighted');
    });
    
    const targetMarker = document.querySelector(`[data-id="${vehicleId}"]`);
    if (targetMarker && targetMarker.classList.contains('map-marker')) {
        targetMarker.classList.add('highlighted');
    }
}

document.getElementById('vehicle-list').addEventListener('click', function(event) {
    const card = event.target.closest('.vehicle-card');
    if (card) {
        const vehicleId = card.getAttribute('data-id');
        highlightVehicle(vehicleId);
    }
});

// ================================================================
// 11. STARTUP
// ================================================================
// If the user is already logged in (e.g., page refresh),
// load the fleet data automatically.
// ================================================================

// Check if the main app is already visible
if (!mainApp.hidden) {
    loadFleetData();
}

// ================================================================
// 12. CONSOLE LOG (For Debugging)
// ================================================================
// This helps you know which version is running
console.log('🚀 FleetDash loaded - using API at: ' + API_BASE_URL);
console.log('💡 Check the Network tab to see API calls');
// ================================================================