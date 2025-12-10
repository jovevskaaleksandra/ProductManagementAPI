## How to build
--dotnet ef migrations add InitialCreate --project .\DataLayer\DataLayer.csproj --startup-project .\ProductManagementAPI\ProductManagementAPI.csproj
--dotnet ef database update --project .\DataLayer\DataLayer.csproj --startup-project .\ProductManagementAPI\ProductManagementAPI.csproj

insert into Products  (Id, Name, Description, Quantity)
values 
('c389cfe9-b0cd-40ab-af2e-cf4f331b6162', 'Product 1', 'Description for product 1', 3),
('1b7ff82c-8c64-4a6b-8f95-c132d6de3374', 'Product 2', 'Description for product 2', 4),
('85860d43-6bb7-491e-9e7a-68317994bd21', 'Product 3', 'Description for product 3', 1)

