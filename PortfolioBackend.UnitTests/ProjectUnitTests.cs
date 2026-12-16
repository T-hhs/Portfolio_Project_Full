

using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PortfolioBackend.Features.Projects.CreateProject;
using PortfolioBackend.Features.Projects.DeleteProject;
using PortfolioBackend.Features.Projects.GetProject;
using PortfolioBackend.Features.Projects.UpdateProject;

namespace PortfolioBackend.UnitTests;

public class UnitTest1
{


    [Theory]
    [InlineData("title")]
    [InlineData("longnameofproject")]
    public async Task MaakProjectEndpoint_Test_MemoryDatabase(string projectNaam)
    {

        //ARRANGE
        var _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();

        var _contextOptions = new DbContextOptionsBuilder<backendDB>()
            .UseSqlite(_connection)
            .Options;

        var context = new backendDB(_contextOptions);

        if (context.Database.EnsureCreated())
        {
            var request = new CreateProjectRequest(projectNaam,"longdescription","www.testlink.nl/bestaatNiet","category");
            
            //ACT
            await CreateProjectHandler.CreateProjectHandle(request, context, new CancellationToken());

            var proj = await context.Projects.FirstOrDefaultAsync(proj => proj.Title == projectNaam, new CancellationToken());

            //ASSERT
            Assert.NotNull(proj);
        }
        else
        {
            Assert.True(false);
        }
    }

    [Fact]
    public async Task DeleteProject_Test()
    {
        
        //ARRANGE
        var _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();

        var _contextOptions = new DbContextOptionsBuilder<backendDB>()
            .UseSqlite(_connection)
            .Options;

        var context = new backendDB(_contextOptions);

        if (context.Database.EnsureCreated())
        {
            context.Projects
                .Add(new Project {Title = "test1", Category = "cat", Date = "dateNotImportant", GitLink = "unimportant", Description = "unimportant"});
            context.Projects
                .Add(new Project {Title = "test2", Category = "cat", Date = "dateNotImportant", GitLink = "unimportant", Description = "unimportant"});
            await context.SaveChangesAsync();
            
            //ACT
            await DeleteProjectHandler.DeleteProjectHandle(1, context, new CancellationToken());

            var proj = await context.Projects.FirstOrDefaultAsync(proj => proj.Title == "test1", new CancellationToken());

            //ASSERT
            Assert.Null(proj);
        }
        else
        {
            Assert.True(false);
        }
    }

    [Theory]
    [InlineData("newName")]
    public async Task UpdateProject_Test(string newName)
    {
        
        //ARRANGE
        var _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();

        var _contextOptions = new DbContextOptionsBuilder<backendDB>()
            .UseSqlite(_connection)
            .Options;

        var context = new backendDB(_contextOptions);

        if (context.Database.EnsureCreated())
        {
            context.Projects
                .Add(new Project {Title = "test1", Category = "cat", Date = "dateNotImportant", GitLink = "unimportant", Description = "unimportant"});
            await context.SaveChangesAsync();

            var request = new UpdateProjectRequest {Title = newName, Category = "cat", GitLink = "unimportant", Description = "unimportant"};
            
            //ACT
            await UpdateProjectHandler.UpdateProjectHandle(1, request, context, new CancellationToken());

            var proj = await context.Projects.FirstOrDefaultAsync(proj => proj.Id == 1, new CancellationToken());

            //ASSERT
            Assert.Equal(newName, proj.Title);
        }
        else
        {
            Assert.True(false);
        }
    }

    [Fact]
    public async Task getProjectTest()
    {
        
        //ARRANGE
        var _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();

        var _contextOptions = new DbContextOptionsBuilder<backendDB>()
            .UseSqlite(_connection)
            .Options;

        var context = new backendDB(_contextOptions);

        if (context.Database.EnsureCreated())
        {
            context.Projects
                .Add(new Project {Title = "test1", Category = "cat", Date = "dateNotImportant", GitLink = "unimportant", Description = "unimportant"});
            await context.SaveChangesAsync();

            //ACT
            IResult result = await GetProjectHandler.GetProjectHandle(1, context, new CancellationToken());
            

            //ASSERT
            var expectedResponse = new GetProjectResponse(1,"","","","","");
            Assert.Equal(TypedResults.Ok(expectedResponse).GetType(), result.GetType());
        }
        else
        {
            Assert.True(false);
        }
    }
    
}
