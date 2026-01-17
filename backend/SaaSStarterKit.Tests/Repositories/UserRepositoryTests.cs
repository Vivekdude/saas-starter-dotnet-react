using Microsoft.EntityFrameworkCore;
using FluentAssertions;
using SaaSStarterKit.Core.Entities;
using SaaSStarterKit.Core.Enums;
using SaaSStarterKit.Infrastructure.Data;
using SaaSStarterKit.Infrastructure.Repositories;
using Xunit;

namespace SaaSStarterKit.Tests.Repositories;

public class UserRepositoryTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly UserRepository _repository;

    public UserRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _repository = new UserRepository(_context);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [Fact]
    public async Task AddAsync_ShouldAddUser()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            PasswordHash = "hash",
            FirstName = "Test",
            LastName = "User",
            Role = UserRole.User
        };

        // Act
        var result = await _repository.AddAsync(user);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(user.Id);

        var savedUser = await _context.Users.FindAsync(user.Id);
        savedUser.Should().NotBeNull();
    }

    [Fact]
    public async Task GetByEmailAsync_WithExistingEmail_ShouldReturnUser()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            PasswordHash = "hash",
            FirstName = "Test",
            LastName = "User"
        };
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByEmailAsync("test@example.com");

        // Assert
        result.Should().NotBeNull();
        result!.Email.Should().Be("test@example.com");
    }

    [Fact]
    public async Task GetByEmailAsync_WithNonExistingEmail_ShouldReturnNull()
    {
        // Act
        var result = await _repository.GetByEmailAsync("nonexistent@example.com");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetPagedAsync_ShouldReturnPagedResults()
    {
        // Arrange
        for (int i = 0; i < 15; i++)
        {
            await _context.Users.AddAsync(new User
            {
                Id = Guid.NewGuid(),
                Email = $"user{i}@example.com",
                PasswordHash = "hash",
                FirstName = $"User{i}",
                LastName = "Test"
            });
        }
        await _context.SaveChangesAsync();

        // Act
        var (users, totalCount) = await _repository.GetPagedAsync(1, 10);

        // Assert
        users.Should().HaveCount(10);
        totalCount.Should().Be(15);
    }

    [Fact]
    public async Task GetPagedAsync_WithSearch_ShouldFilterResults()
    {
        // Arrange
        await _context.Users.AddAsync(new User
        {
            Id = Guid.NewGuid(),
            Email = "john@example.com",
            PasswordHash = "hash",
            FirstName = "John",
            LastName = "Doe"
        });
        await _context.Users.AddAsync(new User
        {
            Id = Guid.NewGuid(),
            Email = "jane@example.com",
            PasswordHash = "hash",
            FirstName = "Jane",
            LastName = "Smith"
        });
        await _context.SaveChangesAsync();

        // Act
        var (users, totalCount) = await _repository.GetPagedAsync(1, 10, "john");

        // Assert
        users.Should().HaveCount(1);
        totalCount.Should().Be(1);
        users.First().FirstName.Should().Be("John");
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateUser()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            PasswordHash = "hash",
            FirstName = "Test",
            LastName = "User"
        };
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
        _context.Entry(user).State = EntityState.Detached;

        // Act
        user.FirstName = "Updated";
        await _repository.UpdateAsync(user);

        // Assert
        var updatedUser = await _context.Users.FindAsync(user.Id);
        updatedUser!.FirstName.Should().Be("Updated");
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveUser()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            PasswordHash = "hash",
            FirstName = "Test",
            LastName = "User"
        };
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        // Act
        await _repository.DeleteAsync(user);

        // Assert
        var deletedUser = await _context.Users.FindAsync(user.Id);
        deletedUser.Should().BeNull();
    }
}
