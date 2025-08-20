import requests
import time

MATCHMAKING_SERVICE_HOST = "http://matchmaking.service:8080"

user_ids = ["test_user1", "test_user2", "test_user3"]

time.sleep(10)
print("Start test run execution")

def search_match(user_id):
    url = f"{MATCHMAKING_SERVICE_HOST}/matches/search?userId={user_id}"
    response = requests.post(url)
    if response.status_code >= 300:
        raise Exception("Bad status_code")

def get_complete_match(user_id):
    url = f"{MATCHMAKING_SERVICE_HOST}/matches?userId={user_id}"
    response = requests.get(url)
    if response.status_code >= 300:
        raise Exception("Bad status_code")
    return response.json()

for user_id in user_ids:
    search_match(user_id)
    print(f"POST {user_id} OK")
    time.sleep(0.1)

first_response = {}
for user_id in user_ids:
    curr_response = get_complete_match(user_id)
    print(f"GET {user_id}: {curr_response}")
    if not first_response:
        first_response = curr_response
        continue

    if first_response == curr_response:
        print(f"✅ Responses match for {user_id}")
    else:
        print(f"❌ Responses do NOT match for {user_id}")