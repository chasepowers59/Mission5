var builder = WebApplication.CreateBuilder(args);

//Setup services
builder.Services.AddControllersWithViews();

var app = builder.Build();// builder is an instance of 'webapplication'
// wwwroot is publicly accessible


app.UseDefaultFiles(); // if using MVC, not needed

app.UseStaticFiles(); // css and js

app.UseHttpsRedirection(); // if i put in http, it will auto do https
app.UseRouting(); // pass to a page, or redirect.


app.UseAuthorization();


app.MapControllerRoute( // if they do nothing, the default action is use home controller, and Index file (home)
    name: "default", pattern: "{ Controller = Home}/{action=FanMail}/{id?}"); // sets controller file, then view file, and any information you want passed
// the '?' means that they might not have an id, so it can be blank, but we hardcode in the path for Controller/View.

app.Run();
