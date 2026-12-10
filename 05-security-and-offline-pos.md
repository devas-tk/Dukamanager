# 5. Security and Offline POS

## 5.1 Security principles

-   Least privilege for users, services, and deployment credentials.
-   Server-side authorization on every protected operation.
-   Business data isolation enforced by backend context and database
    access patterns.
-   HTTPS for all deployed traffic.
-   Secrets stored outside source control.
-   Passwords stored only as secure password hashes.
-   Session cookies configured securely; protect state-changing requests
    against CSRF.
-   Rate-limit login, password recovery, payment verification, and
    sensitive endpoints.
-   Validate all client input and apply database constraints as a second
    line of defense.
-   Record sensitive actions in an append-only audit log.
-   Never log passwords, session tokens, provider secrets, or
    unnecessary personal/payment data.

## 5.2 Audit requirements

Audit at least: - authentication and session administration events, -
user and permission changes, - product price changes, - stock receipts
and adjustments, - sale completion, voids, and returns, - payment
verification and reconciliation, - expense creation and changes, -
business configuration changes.

Capture actor, action, entity, timestamp, request/correlation ID, reason
where required, and safe before/after values. Restrict audit access and
do not allow ordinary users to alter audit history.

## 5.3 Offline POS design

Offline checkout is a controlled continuity feature, not a guarantee
that disconnected devices share a globally current stock figure.

### Client preparation

-   Cache the application shell and an authorized, limited
    product/pricing snapshot.
-   Store pending transactions durably in IndexedDB.
-   Generate a UUID transaction identifier and idempotency key before
    queueing.
-   Record device identity, cashier identity, client time, catalog
    version, and payload version.
-   Display a clear offline state and explain that queued sales remain
    provisional.

### Queue lifecycle

``` text
Created offline
      |
      v
Stored durably in IndexedDB
      |
      v
Awaiting synchronization
      |
      v
Submitted to server
      |
      +---- accepted ----> Synchronized / completed
      |
      +---- conflict ----> Rejected or manual review
      |
      +---- temporary error -> Retry with same transaction ID
```

### Server validation

For every queued transaction, the server must: 1. Authenticate/validate
the device and cashier under the approved offline policy. 2. Check the
idempotency key and payload hash. 3. Return the original outcome for an
identical replay. 4. Reject reuse of the same key with a different
payload. 5. Validate product status, price/discount policy, payment
evidence, and stock availability. 6. Run the same transactional
sale-completion logic used for online sales. 7. Persist the sync result
and server reference.

### Conflicts and stale data

-   Never silently rewrite a queued sale to a new price.
-   A stale price, unavailable product, insufficient stock, expired
    authorization, or invalid payment must produce a visible rejection
    or review outcome.
-   Define a maximum queue age and supervisor review process before
    launch.
-   A rejected transaction must remain visible to an authorized user for
    resolution; it must not be reported as a completed sale.

### Payment handling

-   Cash recorded offline remains subject to cashier and shift controls.
-   An offline electronic-payment instruction is not proof of payment.
-   Do not mark M-Pesa or card payment as confirmed until the provider
    or an approved reconciliation process verifies it.
-   The sale must not be marked completed until full payment is
    confirmed under the business rules.

### Device and data protection

-   Minimize cached customer data.
-   Protect local application access and expire/revoke device
    authorization.
-   Provide a way to remove business data from a lost or retired device
    where technically possible.
-   Do not store provider secrets or reusable authentication secrets in
    browser storage.
-   Define what happens when a cashier signs out while queued
    transactions remain.

## 5.4 Backup and recovery

Before production, agree recovery point objective (RPO), recovery time
objective (RTO), retention periods, and backup ownership. Encrypt
backups, restrict access, monitor backup completion, and perform
documented restore drills. A backup is not considered reliable until
restoration has been tested.

## 5.5 Operational security checklist

-   HTTPS and secure headers enabled.
-   Secrets absent from Git and logs.
-   Database not publicly exposed.
-   Least-privilege database account.
-   Dependency and container image updates reviewed.
-   Authentication and authorization tests passing.
-   Audit events verified for critical workflows.
-   Backup restoration tested.
-   Offline queue replay and conflict tests passing.
