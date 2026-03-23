## OneRailAssignemt

This is assignment for recruitment process to OneRail. Solution was prepared according to requirements 
available in _Requirements.md_ file. 

Application is prepared with Aspire orchestration to speed up startup you just need to run 
_OneRailAssignment.AppHost_. API projects conatins .http files with example requests which can be used 
to manually test API within visual studio 2022. Two things need to be mentioned: 

Databases are created new each time you to have them clean when you want to test app. That's mean you 
need to add new products with `Post /products` before calling `Post /inventory` in case of missing 
`ProductId` inventory post request will return 404.

Access to endpoints is RBAC so the proper token must be created and assigned to do it use user-jwts tool. 
First create in project file: `http-client.env.json.user`. Paste into file: 
```
{
  "dev": {
    "tokenRead": "",
    "tokenWrite": ""
  }
}
```
Navigate to project foler in console and call `dotent user-jwts create --role "write"` to create toke with 
write role and `dotent user-jwts create --role "read"` with read role. Assign tokens to coresponding 
properties in `http-client.env.json.user`. You are ready to go. (In InventoryAPI read role is not neede.)
You are ready to manually call APIs with .http files. 

In case of problems with recognizing variables save both json files and http file, close them and open http 
file again then ensure right environment is chosen. Unfortunatelly dynamic reloading is not supported yet.