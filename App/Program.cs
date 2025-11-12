using App.Repository;
using App.Repository.Impl;
using App.Services;
using App.Services.Impl;
using App.Views;
using Microsoft.Extensions.DependencyInjection;

// IEtudiantRepository etudiantRepository = new EtudiantRepository();
// IEtudiantService etudiantService = new EtudiantService(etudiantRepository);
// ConsoleViews consoleViews = new ConsoleViews(etudiantService);
// consoleViews.Run();

var ioc = new ServiceCollection();
ioc.AddSingleton<IEtudiantRepository, EtudiantRepository>();
ioc.AddSingleton<IEtudiantService, EtudiantService>();
ioc.AddTransient<ConsoleViews>();
var provider = ioc.BuildServiceProvider();
var consoleViews = provider.GetRequiredService<ConsoleViews>();
consoleViews.Run();