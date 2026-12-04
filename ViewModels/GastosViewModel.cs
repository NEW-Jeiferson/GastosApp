using CommunityToolkit.Mvvm.ComponentModel;
using Kotlin.Properties;
using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using GastosApp.Models;
using GastosApp.Repositories



namespace GastosApp.ViewModels
{
    public partial class GastosListaViewModel : ObservableObject
    {
        private readonly IGastosRepository _repo;
        public ObservableCollection<Gasto> Gastos { get; } = new();

        [ObservableProperty] private bool estaCargando;
        [ObservableProperty] private bool estaVacia;
        [ObservableProperty] private bool hayError;

        public GastosListaViewModel (IGastosRepository repo)
        {
            _repo = repo;
        }

        [RelayCommand]
        private async Task CargarAsync()
        {
            EstaCargando = true;
            HayError =
        }

    }
}
