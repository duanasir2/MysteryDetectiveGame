
# Mystery Detective Game - Case Format

## 1. Case Information

Each case must contain:

- caseId: Unique ID of the case
- title: Name of the mystery
- description: Short introduction of the crime
- culpritId: ID of the actual culprit

## 2. Suspects

Each suspect must contain:

- id: Unique suspect ID
- name: Suspect's name
- role: Job or position
- description: Short character description
- schedule: List of locations and time intervals

Schedule format:

- roomId: Room where the suspect was present
- startTime: Starting time (HH:mm)
- endTime: Ending time (HH:mm)

## 3. Clues

Each clue must contain:

- id: Unique clue ID
- title: Name of the clue
- description: Explanation of the evidence
- roomId: Room where the clue was discovered
- pointsTo: Related suspect ID or IDs

A clue may be connected to multiple suspects.
A clue does not always directly identify the culprit.

## 4. Statements

Each statement must contain:

- suspectId: ID of the person giving the statement
- text: Statement made by the suspect
- claimedRoom: Room claimed by the suspect
- claimedTime: Time or time interval mentioned in the statement

## 5. Validation Rules

- Every case must have a unique caseId.
- Every suspect must have a unique ID.
- Every clue must have a unique ID.
- All referenced room IDs must exist in mansion.json.
- All referenced suspect IDs must exist in the case.
- Every time interval must have a valid start and end time.
- Exactly one culprit must be defined per case.
- Clues, schedules and statements must support a logically consistent solution.

## 6. Important Notes

- The culpritId is internal game data.
- The player must not see the culprit before solving the case.
- Cases should be designed so the culprit can be identified
  through investigation and evidence.
- All cases must follow this format.
