using Domain.Entities;
using Infrastructure.Services;

var moviesService = new MoviesService();

var moviesList = new List<Movies>
{
    new Movies { title="The Shawshank Redemption", director="Frank Darabont", year=1994, duration=142, genre="Drama", description="История о надежде и дружбе в тюрьме." },
    new Movies { title="The Godfather", director="Francis Ford Coppola", year=1972, duration=175, genre="Crime", description="Эпическая сага о мафиозном клане." },
    new Movies { title="The Dark Knight", director="Christopher Nolan", year=2008, duration=152, genre="Action", description="Бэтмен против безумного Джокера." },
    new Movies { title="Pulp Fiction", director="Quentin Tarantino", year=1994, duration=154, genre="Crime", description="Переплетение историй о жизни преступников." },
    new Movies { title="Forrest Gump", director="Robert Zemeckis", year=1994, duration=142, genre="Drama", description="Невероятное путешествие простодушного мужчины." },
    new Movies { title="Inception", director="Christopher Nolan", year=2010, duration=148, genre="Sci-Fi", description="Крадущийся в снах преступник с уникальной миссией." },
    new Movies { title="Fight Club", director="David Fincher", year=1999, duration=139, genre="Drama", description="Подпольный бойцовский клуб как способ освобождения." },
    new Movies { title="The Matrix", director="Lana Wachowski, Lilly Wachowski", year=1999, duration=136, genre="Sci-Fi", description="Хакер открывает для себя реальность, отличную от привычной." },
    new Movies { title="Goodfellas", director="Martin Scorsese", year=1990, duration=146, genre="Crime", description="История взлёта и падения мафиозного соучастника." },
    new Movies { title="Interstellar", director="Christopher Nolan", year=2014, duration=169, genre="Sci-Fi", description="Группа исследователей отправляется в космическое путешествие." }
};

foreach (var movie in moviesList)
{
    moviesService.Create(movie);
}

var theatersService = new TheatersService();

var theatersList = new List<Theaters>
{
    new Theaters { name = "Cineplex 1", location = "Душанбе", manager = "Ali Rahimov", phone = "+9921234567", capacity = 150 },
    new Theaters { name = "Cinema Star", location = "Худжанд", manager = "Leyla Karimova", phone = "+9922345678", capacity = 200 },
    new Theaters { name = "Movie Palace", location = "Бухара", manager = "Rashid Mirza", phone = "+9923456789", capacity = 250 },
    new Theaters { name = "Golden Screen", location = "Самарканд", manager = "Olga Ivanova", phone = "+9924567890", capacity = 180 },
    new Theaters { name = "Film House", location = "Ташкент", manager = "Akmal Saidov", phone = "+998901234567", capacity = 220 },
    new Theaters { name = "Silver Cinema", location = "Бишкек", manager = "Aida Bekova", phone = "+996555123456", capacity = 160 },
    new Theaters { name = "Premiere Theater", location = "Алма-Ата", manager = "Nursultan Nazarbayev", phone = "+77271234567", capacity = 300 },
    new Theaters { name = "Star Movies", location = "Душанбе", manager = "Farhod Saidov", phone = "+9925678901", capacity = 190 },
    new Theaters { name = "Cinema World", location = "Худжанд", manager = "Marina Petrova", phone = "+9926789012", capacity = 210 },
    new Theaters { name = "Epic Screen", location = "Душанбе", manager = "Rustam Aliyev", phone = "+9927890123", capacity = 170 },
};

foreach (var theater in theatersList)
{
    theatersService.Create(theater);
}

var screeningsService = new ScreeningsService();

var screeningsList = new List<Screenings>
{
    new Screenings { movieid = 1, theaterid = 1, screeningtime = DateTime.Parse("2025-03-15 18:00:00"), ticketprice = 10.00m, availableseats = 150 },
    new Screenings { movieid = 2, theaterid = 2, screeningtime = DateTime.Parse("2025-03-15 20:00:00"), ticketprice = 12.50m, availableseats = 200 },
    new Screenings { movieid = 3, theaterid = 3, screeningtime = DateTime.Parse("2025-03-16 19:30:00"), ticketprice = 11.00m, availableseats = 250 },
    new Screenings { movieid = 4, theaterid = 4, screeningtime = DateTime.Parse("2025-03-16 21:00:00"), ticketprice = 9.50m, availableseats = 180 },
    new Screenings { movieid = 5, theaterid = 5, screeningtime = DateTime.Parse("2025-03-17 17:00:00"), ticketprice = 10.50m, availableseats = 220 },
    new Screenings { movieid = 6, theaterid = 6, screeningtime = DateTime.Parse("2025-03-17 20:30:00"), ticketprice = 13.00m, availableseats = 160 },
    new Screenings { movieid = 7, theaterid = 7, screeningtime = DateTime.Parse("2025-03-18 18:45:00"), ticketprice = 12.00m, availableseats = 300 },
    new Screenings { movieid = 8, theaterid = 8, screeningtime = DateTime.Parse("2025-03-18 19:00:00"), ticketprice = 11.50m, availableseats = 190 },
    new Screenings { movieid = 9, theaterid = 9, screeningtime = DateTime.Parse("2025-03-19 20:15:00"), ticketprice = 10.75m, availableseats = 210 },
    new Screenings { movieid = 10, theaterid = 10, screeningtime = DateTime.Parse("2025-03-19 21:30:00"), ticketprice = 14.00m, availableseats = 170 },
};

foreach (var screening in screeningsList)
{
    screeningsService.Create(screening);
}

var ticketsService = new TicketsService();

var ticketsList = new List<Tickets>
{
    new Tickets { screeningid = 1, customername = "Ivan Petrov", seatnumber = 1, price = 10.00m },
    new Tickets { screeningid = 2, customername = "Maria Ivanova", seatnumber = 2, price = 12.50m },
    new Tickets { screeningid = 3, customername = "Alexey Sidorov", seatnumber = 3, price = 11.00m },
    new Tickets { screeningid = 4, customername = "Elena Smirnova", seatnumber = 4, price = 9.50m },
    new Tickets { screeningid = 5, customername = "Sergey Kuznetsov", seatnumber = 5, price = 10.50m },
    new Tickets { screeningid = 6, customername = "Natalia Volkova", seatnumber = 6, price = 13.00m },
    new Tickets { screeningid = 7, customername = "Dmitry Orlov", seatnumber = 7, price = 12.00m },
    new Tickets { screeningid = 8, customername = "Olga Morozova", seatnumber = 8, price = 11.50m },
    new Tickets { screeningid = 9, customername = "Pavel Fedorov", seatnumber = 9, price = 10.75m },
    new Tickets { screeningid = 10, customername = "Svetlana Nikitina", seatnumber = 10, price = 14.00m },
};

foreach (var ticket in ticketsList)
{
    ticketsService.Create(ticket);
}

