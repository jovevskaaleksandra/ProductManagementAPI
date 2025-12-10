## How to build

### 1. Clone the repository
### 2. Update appsettings.json and ProductsDbContextFactory with your server
### 3. Open Package Manager Console (to execute EF commands so database can be created)
### 4. first command: cd D:\ProductManagementAPI\ProductManagementAPI (make changes on the path if needed)
### 5. second command: dotnet ef database update --project ../DataLayer/DataLayer.csproj --startup-project ../ProductManagementAPI/ProductManagementAPI.csproj
### 6. After succesful execution start the API
### 7. As requested you will see the endpoints to get all products, get product by id, create a product, update a product, delete a product
### 8. When API is started add swagger/index.html in the URL
### 9. To insert dummy products in db you can use following script:

insert into Products  ( Name, Description, Quantity)
values 
('Product 1', 'Description for product 1', 3),
('Product 2', 'Description for product 2', 4),
('Product 3', 'Description for product 3', 1)
