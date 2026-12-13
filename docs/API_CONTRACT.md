# AgriConnect API Contract (agreed by all four members)

Gateway base URL: http://localhost:5000 . Public routes need no token; everything else needs
`Authorization: Bearer <JWT>` (claims: sub, name, role = Farmer|Supplier|Officer|Admin).
Enums are sent as strings. Dates are ISO-8601 UTC. Money is LKR (double).
Request lifecycle: Submitted -> Quoted -> UnderReview -> Approved | Rejected -> Confirmed.

## Public routes (via gateway)
POST /api/farmers/register | /api/farmers/login | /api/suppliers/register | /api/suppliers/login | /api/officers/login | /api/admin/login
Login response: { "token": "...", "expiresAt": "...", "fullName": "..." }  (use `LoginResponse` from Shared.Contracts)

## FarmerService (5001)  - Member 2
POST /api/supply-requests            [Farmer]  {itemName, quantity, deliveryLocation, region, preferredDate}
GET  /api/supply-requests            [Farmer]  own requests
GET  /api/supply-requests/{id}       [Farmer]
GET  /api/supply-requests/{id}/quotations [Farmer] quotations (only after Approved)
POST /api/orders                     [Farmer]  {requestId, quotationId}
GET  /api/orders                     [Farmer]
POST|GET|PUT|DELETE /api/crop-listings  [Farmer write, any authenticated role read]
POST /api/crop-listings/{id}/inquiries  [Supplier] contact a farmer about a listing
GET  /api/farmers/me/dashboard       [Farmer]
## Internal (X-Service-Key)
POST /internal/requests/{requestId}/decision   body RequestDecisionMessage   (from Officer)
POST /internal/orders/{orderId}/delivery       body DeliveryStatusMessage    (from Supplier)

## SupplierService (5002) - Member 3
GET|POST|PUT|DELETE /api/inventory   [Supplier]
GET  /api/requests/open?region=      [Supplier] requests awaiting quotation
POST /api/quotations                 [Supplier] {requestId, unitPrice, stockQuantity, deliveryEstimateDays}
GET  /api/quotations                 [Supplier] own quotations
GET  /api/deliveries                 [Supplier] orders to deliver
PUT  /api/deliveries/{orderId}/status [Supplier] {status: Pending|Dispatched|InTransit|Delivered, note}
GET  /api/suppliers/me/dashboard     [Supplier]
## Internal
POST /internal/requests   body SupplyRequestMessage (from Farmer)
POST /internal/orders     body OrderMessage         (from Farmer)

## OfficerService (5003) - Member 4
GET  /api/verifications/pending      [Officer]
GET  /api/verifications/{requestId}  [Officer] request + its quotations
POST /api/verifications/{requestId}/approve  [Officer] {comment}
POST /api/verifications/{requestId}/reject   [Officer] {comment}  (comment mandatory)
POST|GET /api/recommendations        [Officer] advice for a request/farmer
GET  /api/compliance/report          [Officer]
GET  /api/officers/me/dashboard      [Officer]
## Internal
POST /internal/quotations   body QuotationMessage (from Supplier)

## AdminService (5004) - Admin
See README. Receives events: POST /api/events (X-Service-Key) using PlatformEventDto.

## Events each service MUST publish to AdminService (IAdminEventPublisher)
| EventType | Published by | When | ActorUserId | EntityId | Amount |
|-----------|--------------|------|-------------|----------|--------|
| UserRegistered | Farmer/Supplier service | after register (PayloadJson = UserRegisteredPayload as JSON) | new user id | - | - |
| RequestSubmitted | FarmerService | request saved | farmerId | requestId | - |
| QuotationCreated | SupplierService | quotation saved | supplierId | requestId | total price |
| RequestApproved / RequestRejected | OfficerService | decision saved | officerId | requestId | - |
| OrderConfirmed | FarmerService | order saved | farmerId | requestId | order total |
| CropListed | FarmerService | listing saved | farmerId | listingId | asking price |
| DeliveryStatusUpdated | SupplierService | status changed | supplierId | orderId | - |
Officers are created by the Administrator/seed data, so the OfficerService publishes UserRegistered for each seeded officer on start-up.
