# KTSMS Testing Report (TEMPLATE)

**Student:** _[Name]_  **Student number:** _[Number]_

Run every test case in the brief (TC-01 to TC-55) yourself in the running application, starting from a freshly created database (run both scripts again). Record what **actually** happened and attach a screenshot reference. Do not fill in results you have not observed.

| TC | Description (copy from brief) | Expected result (copy from brief) | Actual result | Pass/Fail | Screenshot |
|---|---|---|---|---|---|
| TC-01 | | | | | |
| TC-02 | | | | | |
| TC-03 | | | | | |
| _…continue to TC-55_ | | | | | |

## Defects found and fixed
| # | Found in TC | Description | Fix | Retested |
|---|---|---|---|---|
| 1 | | | | |

## Sample data used
Use the records from `02_Database/02_SampleData.sql`. Useful ones:
- **KXA 202B**: missing a conductor. Zainab Rashid Bakari (Conductor, same SACCO, unassigned) can complete it.
- **KXB 303C** and **KMXA 333C**: no crew.
- **Sa'id Omar Abdalla**: Rider, unassigned. Try him on a Matatu to see the role check.
- **Hamisi Athman Said**: an Inactive Driver. Try assigning him to see the inactive check.
- **Kasarani Boda SACCO** and **KMXB 444D**: Inactive. Try registering under them, or reactivating the vehicle.
