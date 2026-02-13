using UserManagement.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddSingleton<IUserRepository, InMemoryUserRepository>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Users}/{action=Index}/{id?}");

app.Run();





//Создать класс «User». Определить интерфейс и репозиторий по управлению пользователями, с доступными действиями: добавить, удалить, получить конкретного пользователя, редактировать, вывести всех пользователей.
//Создать веб-сайт по управлению этими пользователями на несколько страниц (без базы данных, использовать подходящий жизненный цикл сервиса для полноценной работы в одном сеансе).
//Весь код можно писать в классе Program.cs или использовать отдельные представления. Обработать возможные ошибочные ситуации, к примеру передачу неверного Id (как в формате так и в плане существования).
