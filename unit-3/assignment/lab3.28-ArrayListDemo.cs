/*
WAP in C# to demonstrate the use of array list by using add(), addRange(), remove(), removeAt(), sort(), insert(), count(), clear(), remoteAt() and search() methods.
Consider a Movie Collection System where you maintain a collection of movie titles using an ArrayList.
Use Add() to add single movies.
Use AddRange() to add multiple movies at once.
Use Remove() to remove a specific movie by name.
Use RemoveAt() to remove a movie at a specific index.
Use Insert() to insert a movie at a particular position.
Use Sort() to sort movie titles alphabetically.
Use Count to get the number of movies.
Use Clear() to remove all movies.
Demonstrate searching for a movie using Contains() or IndexOf().
*/

using System;
using System.Collections;

namespace ArrayListDemo
{
    // class Program
    // {
    //     static void Main(string[] args)
    //     {
    //         // Create an ArrayList to hold movie titles
    //         ArrayList movies = new ArrayList();

    //         // Add single movies
    //         movies.Add("Inception");
    //         movies.Add("The Matrix");
    //         movies.Add("Interstellar");

    //         // Add multiple movies at once
    //         movies.AddRange(new string[] { "The Godfather", "Pulp Fiction", "Forrest Gump" });

    //         Console.WriteLine("Movies after adding:");
    //         DisplayMovies(movies);

    //         // Remove a movie by name
    //         movies.Remove("Pulp Fiction");
    //         Console.WriteLine("\nMovies after removing 'Pulp Fiction':");
    //         DisplayMovies(movies);

    //         // Remove a movie at index 2
    //         movies.RemoveAt(2);
    //         Console.WriteLine("\nMovies after removing movie at index 2:");
    //         DisplayMovies(movies);

    //         // Insert a movie at index 1
    //         movies.Insert(1, "The Dark Knight");
    //         Console.WriteLine("\nMovies after inserting 'The Dark Knight' at index 1:");
    //         DisplayMovies(movies);

    //         // Sort the movies alphabetically
    //         movies.Sort();
    //         Console.WriteLine("\nMovies after sorting:");
    //         DisplayMovies(movies);

    //         // Count the number of movies
    //         Console.WriteLine($"\nTotal number of movies: {movies.Count}");

    //         // Search for a movie
    //         string searchMovie = "Inception";
    //         if (movies.Contains(searchMovie))
    //         {
    //             Console.WriteLine($"'{searchMovie}' found at index: {movies.IndexOf(searchMovie)}");
    //         }
    //         else
    //         {
    //             Console.WriteLine($"'{searchMovie}' not found in the list.");
    //         }

    //         // Clear all movies
    //         movies.Clear();
    //         Console.WriteLine($"\nMovies cleared. Total movies now: {movies.Count}");
    //     }

    //     static void DisplayMovies(ArrayList movies)
    //     {
    //         foreach (var movie in movies)
    //         {
    //             Console.WriteLine(movie);
    //         }
    //     }
    // }
}
