# Matches Service

A simple service for creating and retrieving matches between users.

## Run

Start the service with:
```bash
docker-compose up
```
The service will be available at http://localhost:5000

## Endpoints

### Search Match
```bash
curl -X POST "http://localhost:5000/matches/search?userId=user1"
```

Returns:
- 201 — successfully created match request
- 400 — bad user input
- 409 — match request already created

### Get Completed Match
```bash
curl -X POST "http://localhost:5000/matches/search=user1"
```

Returns:
- 200 — match exists
- 202 — match is in progress
- 400 — bad user input
- 404 — user is not proceeding

Response:
```json
{
  "matchId": "guid-string",
  "userIds": ["user1", "user2", "user3"]
}
```

⚠️ Important: After you call POST /matches/search for a user in the list, this
completed match will be cleaned up for all of those users.

## Workflow

- POST /matches/search — initiates a match search for a given user.
- Once multiple users have requested a search, they are grouped into a match.
- GET /matches — retrieves the current match for a given user (if any).
- Any new POST /matches/search cleanup will remove existing match for users in this match and restarts the search.

## Helping tools

- Kafka UI: http://localhost:8082/
- Redis UI: http://localhost:8083/
