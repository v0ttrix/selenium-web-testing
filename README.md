# Selenium Web Testing Suite

This project contains 33 Selenium WebDriver MSTest test cases for "THE Event!" web application.

## Test Results

21 tests PASS (working features):
- 12 province navigation tests
- 6 participant count validation tests  
- 3 navigation link tests (2 pass, 1 exposes missing link)

12 tests intentionally FAIL to reveal bugs:
- Incorrect pricing logic (wrong base values and decimal suffix)
- Incorrect 10% discount calculation
- Missing "Conestoga College" link
- Phone format "(519)555-1234" rejected although valid per specification

## Test Structure

All tests follow AAA pattern (Arrange, Act, Assert) with clear naming conventions and comprehensive comments.

## Technologies Used

- C# .NET 8
- Selenium WebDriver
- MSTest Framework
- Chrome WebDriver

## Running Tests

```bash
dotnet test
```
