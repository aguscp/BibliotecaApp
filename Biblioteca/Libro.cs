using System;
using System.Text.RegularExpressions;

namespace Biblioteca
{
    internal class Libro
    {

        private string titulo;
        private string autor;
        private string editorial;

        public Libro(string titulo, string autor, string editorial)
        {
            // Validaciones básicas para saber si viene null o vacio
            if (string.IsNullOrWhiteSpace(titulo)) throw new ArgumentException("El título no puede estar vacío.");
            if (!Regex.IsMatch(titulo, @"^[A-Za-z0-9ÁÉÍÓÚáéíóúÑñ\s]+$")) throw new ArgumentException("El título solo puede contener letras, números y espacios.");
            if (string.IsNullOrWhiteSpace(autor)) throw new ArgumentException("El autor no puede estar vacío.");
            if (!Regex.IsMatch(autor, @"^[A-Za-z0-9ÁÉÍÓÚáéíóúÑñ\s]+$")) throw new ArgumentException("El autor solo puede contener letras, números y espacios.");
            if (string.IsNullOrWhiteSpace(editorial)) throw new ArgumentException("La editorial no puede estar vacía.");
            if (!Regex.IsMatch(editorial, @"^[A-Za-z0-9ÁÉÍÓÚáéíóúÑñ\s]+$")) throw new ArgumentException("La editorial solo puede contener letras, números y espacios.");

            this.titulo = titulo;
            this.autor = autor;
            this.editorial = editorial;
        }
        public string getTitulo() { return this.titulo; }

        // ToString para mostrar el libro desde listarLibros()
        public override string ToString() => $"Título: {titulo} | Autor: {autor} | Editorial: {editorial}";

    }
}
