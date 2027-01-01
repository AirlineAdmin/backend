var builder = DistributedApplication.CreateBuilder(args);


// Loads environment variables from .env file.
if (File.Exists("../.env"))
{
    DotNetEnv.Env.Load("../.env");
}

var messaging = builder.AddKafka("messaging")
    .WithDataVolume();

var garnetCache = builder.AddGarnet("garnetCache")
    .WithDataVolume();


var userDbUsername = builder.AddParameter("userDbUsername", true);
var userDbPassword = builder.AddParameter("userDbPassword", true);

userDbUsername.Resource.TrySetValue(Environment.GetEnvironmentVariable("AA_USERDB_USER") ?? "AirlineAdmin");
userDbPassword.Resource.TrySetValue(Environment.GetEnvironmentVariable("AA_USERDB_PASS") ?? "InsecureAF");


var userDb = builder.AddPostgres("userDb",userDbUsername,userDbPassword)
    .WithDataVolume();


var userApi = builder.AddDotnetProject("userApi","../AirlineAdmin.User.API")
    .WithReference(userDb)
    .WaitFor(userDb);


var financeDbUsername = builder.AddParameter("financeDbUsername", true);
var financeDbPassword = builder.AddParameter("financeDbPassword", true);

financeDbUsername.Resource.TrySetValue(Environment.GetEnvironmentVariable("AA_FINANCEDB_USER") ?? "AirlineAdmin");
financeDbPassword.Resource.TrySetValue(Environment.GetEnvironmentVariable("AA_FINANCEDB_PASS") ?? "InsecureAF");

var financeDb = builder.AddPostgres("financeDb",financeDbUsername,financeDbPassword)
    .WithDataVolume();


var financeApi = builder.AddDotnetProject("financeApi","../AirlineAdmin.Finance.API")
    .WithReference(financeDb)
    .WaitFor(financeDb)
    .WithReference(garnetCache)
    .WaitFor(garnetCache)
    .WithReference(messaging)
    .WaitFor(messaging)
    .WithReference(userApi);




var aircraftDb = builder.AddMongoDB("aircraftDb")
    .WithDataVolume();

var aircraftApi = builder.AddDotnetProject("aircraftApi", "../AirlineAdmin.Aircraft.API")
    .WithReference(aircraftDb)
    .WaitFor(aircraftDb)
    .WithReference(userApi)
    .WithReference(financeApi);

var airlineDb = builder.AddMongoDB("airlineDb")
    .WithDataVolume();

var airlineApi = builder.AddDotnetProject("airlineApi", "../AirlineAdmin.Airline.API")
    .WithReference(airlineDb)
    .WaitFor(airlineDb)
    .WithReference(userApi)
    .WaitFor(userApi);

var lobbyDb = builder.AddMongoDB("lobbyDb")
    .WithDataVolume();

var lobbyApi = builder.AddDotnetProject("lobbyApi", "../AirlineAdmin.Lobby.API")
    .WithReference(lobbyDb)
    .WaitFor(lobbyDb)
    .WithReference(userApi)
    .WaitFor(userApi);

builder.Build().Run();
