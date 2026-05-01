using Microsoft.EntityFrameworkCore;
using SoapCore;
using SOAPPRODUCEWEBSERVICE.Calcservice;
using SOAPPRODUCEWEBSERVICE.Models;
using SOAPPRODUCEWEBSERVICE.Order_Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<LmsContext>(options=>options.UseSqlServer("Data Source=localhost;Initial Catalog=LMS;Integrated Security=True;Encrypt=False;Trust Server Certificate=true"));    
builder.Services.AddSingleton<ICalcService, Calcservcieimpl>();
builder.Services.AddSingleton<IOrderService,OrderServiceimpl >();
builder.Services.AddSoapCore();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseRouting();

app.UseAuthorization();

app.UseEndpoints(endpoints =>
{
    endpoints.UseSoapEndpoint<ICalcService>("/Calcservice.asmx", new SoapEncoderOptions(), SoapSerializer.XmlSerializer);
    endpoints.UseSoapEndpoint<ICalcService>("/DigitalCalcservice.asmx", new SoapEncoderOptions(), SoapSerializer.XmlSerializer);
    endpoints.UseSoapEndpoint<IOrderService>(
            "/OrderService.asmx",
            new SoapEncoderOptions(),
            SoapSerializer.XmlSerializer  );
});



app.MapControllers();
List<fruit> fruits = new List<fruit>
{
    new fruit{id=1,name="ornage",colour="elow"},
        new fruit{id=2,name="dragon",colour="white"},
        new fruit{id=3,name="bun",colour="red"},
};
List<Customer> customers = new List<Customer>
{
    new Customer { Id = 1, Name = "Vinay", City = "Bangalore" },
    new Customer { Id = 2, Name = "Raj", City = "Hyderabad" },
    new Customer { Id = 3, Name = "Amit", City = "Chennai" }
};
app.MapGet("/users", () => "hello welcome users");
app.MapGet("/customer", (string customername) => "hello" + customername + "welcome to minimal api extend your skills in webservcies");
app.MapGet("/customers", () => customers);
app.MapGet("/fruits", () => fruits);
app.MapGet("/GetCoursemasterslist", (LmsContext context) => context.Coursemasters);


app.MapGet("/singlecourse", (LmsContext context , int id) => context.Coursemasters.FirstOrDefault(course=>course.Id == id));
app.Run();
public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string City { get; set; }
}
public class fruit
{
    public int id { get; set; }
    public string name  { get; set; }
    public string colour{ get; set; }

}