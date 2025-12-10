## How to build
--dotnet ef migrations add InitialCreate --project .\DataLayer\DataLayer.csproj --startup-project .\ProductManagementAPI\ProductManagementAPI.csproj
--dotnet ef database update --project .\DataLayer\DataLayer.csproj --startup-project .\ProductManagementAPI\ProductManagementAPI.csproj


insert into Products  ( Name, Description, Quantity)
values 
('Product 1', 'Description for product 1', 3),
 ('Product 2', 'Description for product 2', 4),
('Product 3', 'Description for product 3', 1)



dotnet ef migrations add InitialCreate --project ../DataLayer/DataLayer.csproj --startup-project ../ProductManagementAPI/ProductManagementAPI.csproj
dotnet ef database update --project ../DataLayer/DataLayer.csproj --startup-project ../ProductManagementAPI/ProductManagementAPI.csproj

