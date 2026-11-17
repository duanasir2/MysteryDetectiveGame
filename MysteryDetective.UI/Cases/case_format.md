# Case JSON Format

- caseId, title, description
- culprit: suspect id
- suspects: id, name, schedule (list of {room, startTime, endTime})
- clues: id, description, roomId, pointsTo (suspect id)
- statements: suspectId, text, claimedRoom, claimedTime