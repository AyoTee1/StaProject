using System.Globalization;
using StaProject.Models;
using StaProject.Services;
using StaProject.Utilities;
using NUnit.Framework;
using Reqnroll;

namespace StaProject  .StepDefinitions;

[Binding]
public class UserSteps(ScenarioContext context, UsersApi usersApi)
{
    [When("I retrieve all users")]
    public async Task WhenIRetrieveAllUsers() => await usersApi.GetAllUsersAsync();
    
    [When("I filter users by {string} with value {string}")]
    public async Task WhenIFilterUsersByStringWithValueString(string key, string value) => await usersApi.FilterAsync(key, value);

    [Then("the number of users with {string} hair should match the filtered total")]
    public void ThenTheNumberOfUsersWithStringHairShouldMatchTheFilteredTotal(string colour)
    {
        var all = context.Get<UsersResponse>(ContextKeys.AllUsers);
        var filtered = context.Get<UsersResponse>(ContextKeys.FilteredUsers);

        var linqCount = all.Users.Count(u =>
            string.Equals(u.Hair?.Color, colour, StringComparison.OrdinalIgnoreCase));

        TestContext.Out.WriteLine($"Users with {colour} hair (LINQ): {linqCount}; filter endpoint total: {filtered.Total}");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(all.Users, Has.Count.EqualTo(all.Total), "limit=0 should return the whole dataset.");
            Assert.That(linqCount, Is.GreaterThan(0), $"Expected at least one user with {colour} hair.");
            Assert.That(linqCount, Is.EqualTo(filtered.Total), "LINQ count differs from /users/filter total.");
            Assert.That(filtered.Users, Has.Count.EqualTo(filtered.Total), "Filter response should return every match (limit=0).");
        }
    }

    [When("I add a new user with the following details")]
    public async Task WhenIAddANewUserWithTheFollowingDetails(DataTable table)
    {
        var row = table.Rows[0];
        var user = new User
        {
            FirstName = row["FirstName"],
            LastName = row["LastName"],
            Age = int.Parse(row["Age"], CultureInfo.InvariantCulture),
            Gender = row["Gender"],
            Hair = new Hair { Color = row["HairColor"], Type = row["HairType"] },
            Address = new Address
            {
                Street = row["Street"],
                City = row["City"],
                State = row["State"],
                StateCode = row["StateCode"],
                PostalCode = row["PostalCode"],
                Country = row["Country"],
                Coordinates = new Coordinates
                {
                    Lat = double.Parse(row["Lat"], CultureInfo.InvariantCulture),
                    Lng = double.Parse(row["Lng"], CultureInfo.InvariantCulture)
                }
            }
        };

        context[ContextKeys.RequestUser] = user;
        await usersApi.AddUserAsync(user);
    }

    [Then("the created user should have an id assigned")]
    public void ThenTheCreatedUserShouldHaveAnIdAssigned() =>
        Assert.That(context.Get<User>(ContextKeys.CreatedUser).Id, Is.Not.Null.And.GreaterThan(0));

    [Then("the created user should match the request")]
    public void ThenTheCreatedUserShouldMatchTheRequest()
    {
        var expected = context.Get<User>(ContextKeys.RequestUser);
        var actual = context.Get<User>(ContextKeys.CreatedUser);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(actual.FirstName, Is.EqualTo(expected.FirstName));
            Assert.That(actual.LastName, Is.EqualTo(expected.LastName));
            Assert.That(actual.Age, Is.EqualTo(expected.Age));
            Assert.That(actual.Gender, Is.EqualTo(expected.Gender));
            Assert.That(actual.Hair?.Color, Is.EqualTo(expected.Hair!.Color));
            Assert.That(actual.Hair?.Type, Is.EqualTo(expected.Hair!.Type));
            Assert.That(actual.Address, Is.Not.Null);
            Assert.That(actual.Address?.Street, Is.EqualTo(expected.Address!.Street));
            Assert.That(actual.Address?.City, Is.EqualTo(expected.Address!.City));
            Assert.That(actual.Address?.State, Is.EqualTo(expected.Address!.State));
            Assert.That(actual.Address?.StateCode, Is.EqualTo(expected.Address!.StateCode));
            Assert.That(actual.Address?.PostalCode, Is.EqualTo(expected.Address!.PostalCode));
            Assert.That(actual.Address?.Country, Is.EqualTo(expected.Address!.Country));
            Assert.That(actual.Address?.Coordinates?.Lat, Is.EqualTo(expected.Address!.Coordinates!.Lat));
            Assert.That(actual.Address?.Coordinates?.Lng, Is.EqualTo(expected.Address!.Coordinates!.Lng));
        }
    }
}
