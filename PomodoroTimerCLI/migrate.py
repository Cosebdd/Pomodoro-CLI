import glob
import json
import os
import sys
import uuid


def migrate_file(path):
    lines = open(path, "r", encoding="utf-8").read().splitlines()
    if not lines:
        return False

    session_id = str(uuid.uuid4())
    session_name = json.loads(lines[0])["Title"][:-2]
    
    time_interval_id = None
    last_title = None
    
    new_content = ""

    for line in lines:
        event = json.loads(line)
        if (not "SessionId" in event):
            event["SessionId"] = session_id
        if (not "SessionName" in event):
            event["SessionName"] = session_name
        if (not "TimeIntervalId" in event):
            time_interval_id = time_interval_id if event["Title"] == last_title else str(uuid.uuid4())
            last_title = event["Title"]
            event["TimeIntervalId"] = time_interval_id
            
        new_content+=json.dumps(event) + "\n"

    tmp = path + ".tmp"
    open(tmp, "w", encoding="utf-8").write(new_content)
    os.replace(tmp, path)
    return


def main():
    history_dir = sys.argv[1] if len(sys.argv) > 1 else "."
    files = sorted(glob.glob(os.path.join(history_dir, "*.ndjson")))
    for p in files:
        migrate_file(p)
        print("migrated " + os.path.basename(p))


if __name__ == "__main__":
    main()
