FleetDash — Business Requirements
## 1. Project Overview
FleetDash is a transportation scheduling and dispatch management application designed to coordinate passenger reservations, vehicle assignments, and driver availability.
The application will allow passengers to submit transportation requests and provide dispatchers with tools to review reservations, evaluate scheduling availability, assign resources, and manage trips.
The initial version will focus on one-way passenger transportation using sprinter vans.
## 2. User Roles
## 2.1 Passenger
Passengers can submit transportation requests and cancel their reservations.
## 2.2 Dispatcher
Dispatchers are responsible for:
* Reviewing pending reservations.
* Reviewing scheduling recommendations.
* Selecting vehicles and drivers.
* Approving or rejecting reservations.
* Managing trip assignments.
* Cancelling reservations when operational circumstances require it.
## 2.3 Scheduling Engine
The scheduling engine evaluates reservation requests against vehicle and driver availability and provides assignment recommendations to dispatchers.
It is responsible for:
* Evaluating vehicle and driver availability.
* Checking vehicle passenger capacity.
* Detecting scheduling conflicts.
* Calculating estimated driving times between pickup and drop-off locations.
* Calculating vehicle repositioning time between consecutive trips.
* Accounting for the required scheduling buffer.
* Reccomending eligible vehicle and driver combinations.
## 3. Reservation Management
### FR-001: Submit Reservation
The system must allow passengers to submit transportation requests.
### FR-002: Reservation Information
The system must collect the following information for each reservation:
* Pickup location
* Destination
* Requested pickup date and time
* Passenger count
### FR-003: Pending Reservations
The system must create newly submitted reservations with a Pending status.
### FR-004: Reservation Review
The system must provide dispatchers with access to pending reservations and their associated scheduling evaluation results.
### FR-005: Reservation Approval
The system must allow dispatchers to approve reservations that have a valid vehicle and driver assignment.
### FR-006: Reservation Rejection
The system must allow dispatchers to reject pending reservations.
### FR-007: Reservation Cancellation
The system must allow passengers and dispatchers to cancel reservations, subject to applicable cancellation rules.
## 4. Scheduling and Assignment
### FR-008: Scheduling Evaluation
The system must evaluate reservation requests against available vehicles and drivers.
### FR-009: Vehicle Capacity Validation
The system must identify vehicles with sufficient passenger capacity for a reservation.
### FR-010: Driver Availability Validation
The system must determine whether drivers are available based on their defined work shifts and existing assignments.
### FR-011: Vehicle Availability Validation
The system must exclude vehicles that are inactive, out of service, or already committed to conflicting trips.
### FR-012: Scheduling Conflict Detection
The system must detect scheduling conflicts involving vehicle and driver assignments.
### FR-013: Travel Time Estimation
The system must calculate estimated dirving times between pickup and drop-off locations using geographic routing information.
### FR-014: Vehicle Repositioning Evaluation
The system must calculate whether a vehicle can travel from its previous drop-off location to its next pickup location within the available time, using estimated driving times.
### FR-015: Scheduling Buffer
The system must apply a configurable 15-minute scheduling buffer between trips, in addition to estimated vehicle repositioning times.
### FR-016: Vehicle Repositioning Evaluation
The system must calculate whether a vehicle can travel from its previous drop-off location to its next pickup location within the available time.
### FR-017: Scheduling Buffer
The system must apply a configurable 15-minute scheduling buffer between trips.
### FR-018: Assignment Recommendations
The system must recommend eligible vehicle and driver combinations for pending reservations.
### FR-019: Manual Assignment Selection
The system must allow dispatchers to manually select an eligible vehicle and driver instead of accepting the system’s recommendations.
### FR-020: Assignment Validation
The system must validate manually selected assignments against the same scheduling constraints used for automated recommendations.
### FR-021: No Available Assignment
The system must communicate when no suitable vehicle and driver combination is available for a reservation.
### FR-022: Scheduling Reevaluation
The system must support reevaluating pending reservations when vehicle or driver availability changes.
## 5. Driver Management
### FR-023: Driver Records
The system must maintain driver records containing the information necessary for scheduling.
### FR-024: Driver Shifts
The system must allow each driver to have a defined work shift with a start time and end time.
### FR-025: Driver Assignment History
The system must maintain records of driver assignments to trips.
## 6. Vehicle Management
### FR-026: Vehicle Records
The system must maintain vehicle records containing relevant operational and scheduling information.
### FR-027: Passenger Capacity
The system must maintain the maximum passenger capacity of each vehicle.
### FR-028: Vehicle Operational Status
The system must allow vehicles to be designated as operational, inactive, or out of service.
### FR-029: Vehicle Assignment History
The system must maintain records of vehicle assignments to trips.
## 7. Trip Management
### FR-030: Trip Creation
The system must create an associated scheduled trip when a reservation is approved.
### FR-031: Trip Status Management
The system must support the following trip statuses:
* Scheduled
* InProgress
* Completed
* Cancelled
### FR-032: Trip Progression
The system must allow scheduled trips to transition to InProgress and in-progress trips to transition to Completed.
### FR-033: Trip Cancellation
The system must support cancellation of scheduled trips when their associated reservations are cancelled or operational circumstances prevent transportation.
### FR-034: Historical Trip Records
The system must retain completed and cancelled trip records for historical reporting.
## 8. Dispatcher Management
### FR-035: Reservation Dashboard
The system must provide dispatchers with a view of pending reservations and their scheduling statuses.
### FR-036: Assignment Management
The system must allow dispatchers to review and manage vehicle and driver assignments.
### FR-037: Cancellation Records
The system must record cancellation reasons for dispatcher-initiated cancellations.
### FR-038: Assignment Override History
The system must record when a dispatcher selects an assignment different from the system’s recommendation.
FR-039: The system must support recurring weekly driver schedules, allowing each driver's working days and shift hours to be defined.


## 9. Open Requirements Questions
The following areas require further analysis before implementation:
* Should passengers have accounts, or should reservations initially be submitted without authentication?
* Should passengers be able to modify pending reservations?
* What information should be displayed in the dispatcher dashboard?
* Should dispatchers be able to modify driver shifts?
* How should recurring driver shifts be represented?
* Should the system integrate with an external mapping service for travel-time calculations?
* What reporting capabilities should be included?
* Should passengers receive notifications when reservation statuses change?
* What cancellation policies should apply?
* Should the system support multiple dispatchers working simultaneously?


## 10. Initial Scope Boundaries
The initial version will focus on:
* One-way passenger reservations.
* Dispatcher-reviewed booking approval.
* Sprinter vehicle and driver scheduling.
* Automated scheduling recommendations.
* Manual dispatcher assignment selection.
* Trip lifecycle management.
* Historical reservation and trip records.
Features such as live GPS tracking, passenger-facing route optimization, luggage capacity calculations, and advanced reporting are not part of the initial implementation scope.
