# Airport Management System

A comprehensive .NET 8.0 application for managing airport operations, demonstrating advanced C# and Entity Framework Core features including inheritance, polymorphism, LINQ queries, extension methods, and complex entity relationships.

## Technology Stack

- **.NET**: 8.0
- **Language**: C# 12
- **ORM**: Entity Framework Core 8.0.15
- **Database**: SQL Server
- **Architecture**: Multi-layer (Console, Application Core, Infrastructure)
- **Design Patterns**: Repository Pattern, Service Layer, Dependency Injection

## Project Features

### Core Functionalities
- **Flight Management**: Complete CRUD operations for flights
- **Plane Management**: Aircraft tracking and assignment
- **Passenger Management**: Handle travelers and staff members
- **Reservation System**: Ticket booking and management
- **Polymorphism**: Method overloading and inheritance implementation
- **LINQ Queries**: Advanced data filtering and manipulation
- **Extension Methods**: Custom passenger operations
- **Scheduled Tasks**: Automated flight management

### Entity Framework Core Features
- **Code First Approach**: Database generation from entities
- **Migrations**: Database schema versioning
- **Lazy Loading**: Automatic navigation property loading with proxies
- **Data Annotations**: Entity validation and configuration
- **Fluent API**: Advanced entity relationships configuration
- **Inheritance Mapping**: TPH (Table Per Hierarchy) strategy
- **Complex Relationships**: One-to-Many, Many-to-Many with payload
- **Pre-Conventions**: Global entity configurations

## Project Structure

```
AirportManagement/
├── AM.UI.Console/
│   ├── Program.cs
│   └── AM.UI.Console.csproj
├── AM.ApplicationCore/
│   ├── Domain/
│   │   ├── Passenger.cs
│   │   ├── Staff.cs
│   │   ├── Traveller.cs
│   │   ├── Plane.cs
│   │   ├── Flight.cs
│   │   ├── Ticket.cs
│   │   ├── PlaneType.cs (enum)
│   │   └── TestData.cs
│   ├── Interfaces/
│   │   └── IServiceFlight.cs
│   ├── Services/
│   │   ├── ServiceFlight.cs
│   │   └── PassengerExtension.cs
│   └── AM.ApplicationCore.csproj
├── AM.Infrastructure/
│   ├── AMContext.cs
│   ├── Configurations/
│   │   ├── PlaneConfiguration.cs
│   │   ├── FlightConfiguration.cs
│   │   └── TicketConfiguration.cs
│   ├── Migrations/
│   └── AM.Infrastructure.csproj
└── AirportManagement.sln
```

## Prerequisites

- Visual Studio 2022 or higher
- .NET 8.0 SDK
- SQL Server 2019 or higher (or SQL Server Express)
- SQL Server Management Studio (optional)

## Installation

### 1. Clone the repository
```bash
git clone https://github.com/tayaria/Airport-Management.git
cd Airport-Management
```

### 2. Restore NuGet Packages
```bash
dotnet restore
```

### 3. Update Database Connection String
In `AM.Infrastructure/AMContext.cs`, update the connection string:
```csharp
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    optionsBuilder.UseSqlServer(@"Data Source=YOUR_SERVER;
                                  Initial Catalog=AirportManagementDB;
                                  Integrated Security=true;
                                  TrustServerCertificate=true")
                  .UseLazyLoadingProxies();
}
```

### 4. Apply Migrations
Open Package Manager Console and set **AM.Infrastructure** as default project:
```powershell
Add-Migration InitialCreate
Update-Database
```

### 5. Run the Application
```bash
dotnet run --project AM.UI.Console
```

## Domain Model

### Class Diagram Overview

```
Passenger (Abstract)
├── Staff
│   ├── EmploymentDate: DateTime
│   ├── Function: string
│   └── Salary: decimal
└── Traveller
    ├── HealthInformation: string
    └── Nationality: string

Plane
├── PlaneId: int
├── PlaneType: PlaneType (enum)
├── ManufactureDate: DateTime
├── Capacity: int
└── Flights: ICollection<Flight>

Flight
├── FlightId: int
├── Destination: string
├── Departure: string
├── FlightDate: DateTime
├── EstimatedDuration: int
├── EffectiveDuration: int
├── AirlineLogo: string
├── Plane: Plane
└── Passengers: ICollection<Passenger>

Ticket (Many-to-Many Payload)
├── PassengerFk: int
├── FlightFk: int
├── NumTicket: int
├── Prix: decimal
├── Siege: string
└── VIP: bool
```

## Entity Relationships

### One-to-Many Relationships
- **Plane → Flight**: One plane can have multiple flights
  ```csharp
  public class Plane
  {
      public virtual ICollection<Flight> Flights { get; set; }
  }
  
  public class Flight
  {
      public virtual Plane Plane { get; set; }
      public int PlaneId { get; set; }
  }
  ```

### Many-to-Many with Payload
- **Flight ↔ Passenger**: Through Ticket entity
  ```csharp
  public class Ticket
  {
      public int PassengerFk { get; set; }
      public int FlightFk { get; set; }
      public int NumTicket { get; set; }
      public virtual Passenger Passenger { get; set; }
      public virtual Flight Flight { get; set; }
  }
  ```

### Inheritance (TPH Strategy)
- **Passenger** is the base class
- **Staff** and **Traveller** inherit from Passenger
- Discriminator column: `IsTraveller` (0, 1, or 2)

## Key Features Implementation

### 1. Polymorphism - Method Overloading

```csharp
public class Passenger
{
    // Overload 1: Check with FirstName and LastName
    public bool CheckProfile(string firstName, string lastName)
    {
        return FirstName == firstName && LastName == lastName;
    }
    
    // Overload 2: Check with FirstName, LastName, and Email
    public bool CheckProfile(string firstName, string lastName, string email)
    {
        return FirstName == firstName && 
               LastName == lastName && 
               EmailAddress == email;
    }
}
```

### 2. Polymorphism - Inheritance Override

```csharp
public class Passenger
{
    public virtual void PassengerType()
    {
        Console.WriteLine("I am a passenger");
    }
}

public class Traveller : Passenger
{
    public override void PassengerType()
    {
        Console.WriteLine("I'm a traveller");
    }
}

public class Staff : Passenger
{
    public override void PassengerType()
    {
        Console.WriteLine("I'm a staff member");
    }
}
```

### 3. LINQ Queries

#### Get Flight Dates by Destination
```csharp
public List<DateTime> GetFlightDates(string destination)
{
    return Flights
        .Where(f => f.Destination == destination)
        .Select(f => f.FlightDate)
        .ToList();
}
```

#### Show Flight Details for a Plane
```csharp
public void ShowFlightDetails(Plane plane)
{
    var flights = Flights
        .Where(f => f.PlaneId == plane.PlaneId)
        .Select(f => new { f.FlightDate, f.Destination });
    
    foreach (var flight in flights)
    {
        Console.WriteLine($"Date: {flight.FlightDate}, Destination: {flight.Destination}");
    }
}
```

#### Programmed Flight Number
```csharp
public int ProgrammedFlightNumber(DateTime startDate)
{
    DateTime endDate = startDate.AddDays(7);
    return Flights
        .Count(f => f.FlightDate >= startDate && f.FlightDate < endDate);
}
```

#### Duration Average
```csharp
public double DurationAverage(string destination)
{
    return Flights
        .Where(f => f.Destination == destination)
        .Average(f => f.EstimatedDuration);
}
```

#### Ordered Duration Flights
```csharp
public IEnumerable<Flight> OrderedDurationFlights()
{
    return Flights
        .OrderByDescending(f => f.EstimatedDuration);
}
```

#### Senior Travellers
```csharp
public IEnumerable<Traveller> SeniorTravellers(Flight flight)
{
    return flight.Passengers
        .OfType<Traveller>()
        .OrderBy(t => t.BirthDate)
        .Take(3);
}
```

#### Destination Grouped Flights
```csharp
public void DestinationGroupedFlights()
{
    var grouped = Flights
        .GroupBy(f => f.Destination)
        .Select(g => new { Destination = g.Key, Flights = g.ToList() });
    
    foreach (var group in grouped)
    {
        Console.WriteLine($"Destination: {group.Destination}");
        foreach (var flight in group.Flights)
        {
            Console.WriteLine($"  - Flight {flight.FlightId}");
        }
    }
}
```

### 4. Extension Methods

```csharp
public static class PassengerExtension
{
    public static void UpperFullName(this Passenger passenger)
    {
        if (!string.IsNullOrEmpty(passenger.FirstName))
        {
            passenger.FirstName = char.ToUpper(passenger.FirstName[0]) + 
                                  passenger.FirstName.Substring(1);
        }
        
        if (!string.IsNullOrEmpty(passenger.LastName))
        {
            passenger.LastName = char.ToUpper(passenger.LastName[0]) + 
                                 passenger.LastName.Substring(1);
        }
    }
}
```

## Entity Framework Configuration

### Data Annotations

```csharp
public class Passenger
{
    [Key]
    public int Id { get; set; }
    
    [StringLength(7)]
    public string PassportNumber { get; set; }
    
    [MinLength(3, ErrorMessage = "FirstName must be at least 3 characters")]
    [MaxLength(25, ErrorMessage = "FirstName cannot exceed 25 characters")]
    public string FirstName { get; set; }
    
    [Display(Name = "Date of Birth")]
    [DataType(DataType.Date)]
    public DateTime BirthDate { get; set; }
    
    [EmailAddress]
    public string EmailAddress { get; set; }
    
    [RegularExpression(@"^\d{8}$", ErrorMessage = "Phone number must be 8 digits")]
    public string TelNumber { get; set; }
}

public class Plane
{
    [Range(1, int.MaxValue, ErrorMessage = "Capacity must be positive")]
    public int Capacity { get; set; }
}

public class Staff : Passenger
{
    [DataType(DataType.Currency)]
    public decimal Salary { get; set; }
}

public class Flight
{
    [ForeignKey("Plane")]
    public int PlaneId { get; set; }
}
```

### Fluent API Configuration

#### Plane Configuration
```csharp
public class PlaneConfiguration : IEntityTypeConfiguration<Plane>
{
    public void Configure(EntityTypeBuilder<Plane> builder)
    {
        builder.ToTable("MyPlanes");
        builder.Property(p => p.Capacity)
               .HasColumnName("PlaneCapacity");
    }
}
```

#### Flight Configuration
```csharp
public class FlightConfiguration : IEntityTypeConfiguration<Flight>
{
    public void Configure(EntityTypeBuilder<Flight> builder)
    {
        // Many-to-Many with Passenger through Ticket
        builder.HasMany(f => f.Passengers)
               .WithMany(p => p.Flights)
               .UsingEntity<Ticket>(
                   j => j.HasOne(t => t.Passenger)
                         .WithMany(p => p.Tickets)
                         .HasForeignKey(t => t.PassengerFk),
                   j => j.HasOne(t => t.Flight)
                         .WithMany(f => f.Tickets)
                         .HasForeignKey(t => t.FlightFk),
                   j => j.ToTable("Reservation")
                         .HasKey(t => new { t.PassengerFk, t.FlightFk, t.NumTicket })
               );
        
        // One-to-Many with Plane
        builder.HasOne(f => f.Plane)
               .WithMany(p => p.Flights)
               .HasForeignKey(f => f.PlaneId)
               .OnDelete(DeleteBehavior.SetNull);
    }
}
```

#### Ticket Configuration
```csharp
public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        // Composite Primary Key
        builder.HasKey(t => new { t.PassengerFk, t.FlightFk, t.NumTicket });
        
        // One-to-Many with Passenger
        builder.HasOne(t => t.Passenger)
               .WithMany(p => p.Tickets)
               .HasForeignKey(t => t.PassengerFk);
        
        // One-to-Many with Flight
        builder.HasOne(t => t.Flight)
               .WithMany(f => f.Tickets)
               .HasForeignKey(t => t.FlightFk);
    }
}
```

### Inheritance Configuration

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // Configure TPH Inheritance
    modelBuilder.Entity<Passenger>()
        .HasDiscriminator<int>("IsTraveller")
        .HasValue<Passenger>(0)
        .HasValue<Traveller>(1)
        .HasValue<Staff>(2);
}
```

### Pre-Conventions

```csharp
protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
{
    // Configure all DateTime properties to use datetime2
    configurationBuilder
        .Properties<DateTime>()
        .HaveColumnType("datetime2");
}
```

## Database Context

```csharp
public class AMContext : DbContext
{
    public DbSet<Flight> Flights { get; set; }
    public DbSet<Plane> Planes { get; set; }
    public DbSet<Passenger> Passengers { get; set; }
    public DbSet<Staff> Staffs { get; set; }
    public DbSet<Traveller> Travellers { get; set; }
    public DbSet<Ticket> Tickets { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(@"Data Source=.;
                                      Initial Catalog=AirportManagementDB;
                                      Integrated Security=true;
                                      TrustServerCertificate=true")
                      .UseLazyLoadingProxies();
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new PlaneConfiguration());
        modelBuilder.ApplyConfiguration(new FlightConfiguration());
        modelBuilder.ApplyConfiguration(new TicketConfiguration());
        
        // Inheritance configuration
        modelBuilder.Entity<Passenger>()
            .HasDiscriminator<int>("IsTraveller")
            .HasValue<Passenger>(0)
            .HasValue<Traveller>(1)
            .HasValue<Staff>(2);
    }
    
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveColumnType("datetime2");
    }
}
```

## Test Data

The project includes a `TestData` static class with pre-configured data:

### Planes
- **AirbusA380**: Airbus, Capacity 300, Manufacture Date: 15/03/2015
- **Boing737**: Boing, Capacity 280, Manufacture Date: 10/10/2010
- **AirbusA320**: Airbus, Capacity 260, Manufacture Date: 12/05/2012

### Staff Members
- **Captain01**: John, Captain
- **Hostess01**: Emma, Hostess
- **Hostess02**: Sarah, Hostess

### Travellers
- **Traveller01**: Oliver (Passport: 123)
- **Traveller02**: Sophia (Passport: 456)
- **Traveller03**: William (Passport: 789)
- **Traveller04**: Olivia (Passport: 101)
- **Traveller05**: James (Passport: 102)

### Flights
- Multiple flights to Paris, Madrid, and Lisbon with various dates

## NuGet Packages Required

### AM.ApplicationCore
```xml
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.15" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Proxies" Version="8.0.15" />
```

### AM.Infrastructure
```xml
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.15" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.15" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.0.15" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Proxies" Version="8.0.15" />
```

### AM.UI.Console
```xml
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.15" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="8.0.15" />
```

## Migrations

### Create Initial Migration
```powershell
Add-Migration InitialCreate
Update-Database
```

### Add New Property
```powershell
Add-Migration NewPropertyAirline
Update-Database
```

### Modify Property
```powershell
Add-Migration ModifyAirlineProperty
Update-Database
```

### Rollback Migration
```powershell
Update-Database -Migration PreviousMigrationName
Remove-Migration
```

### Enable Annotations
```powershell
Add-Migration EnableAnnotation
Update-Database
```

### Add Ticket Table
```powershell
Add-Migration AddTable
Update-Database
```

## Usage Examples

### Program.cs Example

```csharp
using AM.ApplicationCore.Domain;
using AM.ApplicationCore.Services;
using AM.Infrastructure;

class Program
{
    static void Main(string[] args)
    {
        // Initialize service
        ServiceFlight serviceFlight = new ServiceFlight();
        serviceFlight.Flights = TestData.listFlights;
        
        // Test polymorphism - overloading
        Passenger passenger = new Passenger
        {
            FirstName = "John",
            LastName = "Doe",
            EmailAddress = "john.doe@example.com"
        };
        
        Console.WriteLine(passenger.CheckProfile("John", "Doe")); // True
        Console.WriteLine(passenger.CheckProfile("John", "Doe", "john.doe@example.com")); // True
        
        // Test polymorphism - inheritance
        Passenger p1 = new Passenger();
        Traveller t1 = new Traveller();
        Staff s1 = new Staff();
        
        p1.PassengerType(); // I am a passenger
        t1.PassengerType(); // I'm a traveller
        s1.PassengerType(); // I'm a staff member
        
        // Test LINQ queries
        var dates = serviceFlight.GetFlightDates("Paris");
        foreach (var date in dates)
        {
            Console.WriteLine(date);
        }
        
        // Test extension method
        passenger.UpperFullName();
        Console.WriteLine($"{passenger.FirstName} {passenger.LastName}"); // John Doe
        
        // Entity Framework operations
        using (var context = new AMContext())
        {
            // Add a flight
            Flight newFlight = new Flight
            {
                Destination = "London",
                Departure = "Tunis",
                FlightDate = DateTime.Now.AddDays(10),
                EstimatedDuration = 180,
                PlaneId = 1
            };
            
            context.Flights.Add(newFlight);
            context.SaveChanges();
            
            // Retrieve and display flights
            var flights = context.Flights.ToList();
            foreach (var flight in flights)
            {
                Console.WriteLine(flight.ToString());
            }
        }
    }
}
```

## Testing

### Unit Testing Setup
Create a test project:
```bash
dotnet new xunit -n AM.Tests
dotnet add reference ../AM.ApplicationCore/AM.ApplicationCore.csproj
```

### Example Test
```csharp
[Fact]
public void CheckProfile_WithValidCredentials_ReturnsTrue()
{
    // Arrange
    var passenger = new Passenger
    {
        FirstName = "John",
        LastName = "Doe"
    };
    
    // Act
    var result = passenger.CheckProfile("John", "Doe");
    
    // Assert
    Assert.True(result);
}
```

## Troubleshooting

### Migration Issues
```powershell
# Remove last migration
Remove-Migration

# Reset database
Update-Database -Migration 0
Drop-Database

# Rebuild migrations
Add-Migration InitialCreate
Update-Database
```

### Connection Issues
- Verify SQL Server is running
- Check connection string in `AMContext.cs`
- Ensure database exists or use `EnsureCreated()`

### Lazy Loading Issues
- Verify `UseLazyLoadingProxies()` is enabled
- Ensure navigation properties are marked `virtual`
- Check `Microsoft.EntityFrameworkCore.Proxies` package is installed

## Best Practices

1. **Always use virtual for navigation properties** when using Lazy Loading
2. **Apply migrations after each model change** to keep database in sync
3. **Use Data Annotations for simple validation** and Fluent API for complex configurations
4. **Implement IDisposable pattern** when using DbContext
5. **Use async operations** for better performance in production
6. **Validate entities before SaveChanges()** to prevent database errors

## Contributing

1. Fork the repository
2. Create feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit changes (`git commit -m 'Add AmazingFeature'`)
4. Push to branch (`git push origin feature/AmazingFeature`)
5. Open Pull Request

## License

This project is licensed under the MIT License.

## Author

Aymen Tayari - aymentayari191@gmail.com

## Acknowledgments

- Microsoft .NET Documentation
- Entity Framework Core Documentation
- C# Programming Guide
