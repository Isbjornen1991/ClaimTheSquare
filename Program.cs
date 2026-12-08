namespace ClaimTheSquare
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();

            app.UseDefaultFiles();
            app.UseStaticFiles();

            var squares = new List<TextObject>();

            app.MapGet("/text-objects", () => squares.ToArray());

            app.MapPost("/text-objects", (ClaimSquareRequest request) =>
            {
                TextObject square = request.ToTextObject();

                if (!square.IsValid())
                {
                    return Results.BadRequest("Invalid square claim.");
                }

                if (squares.Exists(existing => existing.Index == square.Index))
                {
                    return Results.Conflict($"Square {square.Index} is already claimed.");
                }

                squares.Add(square);
                return Results.Ok(true);
            });


            app.Run();
        }
    }
}
