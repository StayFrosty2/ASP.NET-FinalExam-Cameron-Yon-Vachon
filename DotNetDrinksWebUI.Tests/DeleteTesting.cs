using DotNetDrinksWebUI.Controllers;
using DotNetDrinksWebUI.Data;
using DotNetDrinksWebUI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DotNetDrinksWebUI.Tests;

[TestClass]
public class DeleteTesting
{
    private ProductsController _controller;
    private ApplicationDbContext _context;

    public void TestInitialize()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: $"MockDB{Guid.NewGuid()}")
            .Options;

        _context = new ApplicationDbContext(options);

        // Add mock data to the database
        var pro1 = new Product { Id = 1, Name = "Test Product 1", Price = 14, Stock = 25, BrandId = 1, CategoryId = 1};
        var pro2 = new Product { Id = 2, Name = "Test Product 2", Price = 14, Stock = 25, BrandId = 1, CategoryId = 1 };

        _context.Products.AddRange(pro1, pro2);
        _context.SaveChanges();

        // Controller Instance
        _controller = new ProductsController(_context);
    }

    [TestMethod]
    public void GetDeleteReturnsViewResults()
    {
        // Arrange
        var validId = 1;
        // Act
        var result = _controller.Delete(validId);
        // Assert
        Assert.IsInstanceOfType<ViewResult>(result);
    }

    [TestMethod]
    public void PostDeleteRemovesAProduct()
    {
        // Arrange
        var validId = 1;
        var originalTotal = _context.Products.Count();
        // Act
        var delete = _controller.DeleteConfirmed(validId);
        var actualCount = _context.Products.Count();
        // Assert
        Assert.AreNotEqual(actualCount, originalTotal);
    }
}
