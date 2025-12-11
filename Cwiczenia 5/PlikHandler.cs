using System;
using System.IO;

public static class PlikHandler
{
    /// <summary>
    /// Odczytuje zawartość pliku tekstowego ze wskazanej ścieżki.
    /// </summary>
    /// <param name="sciezkaDoPliku">Ścieżka do pliku tekstowego.</param>
    /// <returns>Zawartość pliku jako tekst.</returns>
    public static string Odczytaj(string sciezkaDoPliku)
    {
        if (string.IsNullOrWhiteSpace(sciezkaDoPliku))
            throw new ArgumentException("Ścieżka do pliku nie może być pusta.", nameof(sciezkaDoPliku));

        if (!File.Exists(sciezkaDoPliku))
            throw new FileNotFoundException("Plik nie istnieje.", sciezkaDoPliku);

        return File.ReadAllText(sciezkaDoPliku);
    }

    /// <summary>
    /// Zapisuje tekst do wskazanego pliku. Jeśli plik istnieje, nadpisuje go.
    /// </summary>
    /// <param name="sciezkaDoPliku">Ścieżka do pliku tekstowego.</param>
    /// <param name="tekst">Tekst do zapisania.</param>
    public static void Zapisz(string sciezkaDoPliku, string tekst)
    {
        if (string.IsNullOrWhiteSpace(sciezkaDoPliku))
            throw new ArgumentException("Ścieżka do pliku nie może być pusta.", nameof(sciezkaDoPliku));

        File.WriteAllText(sciezkaDoPliku, tekst);
    }
}
