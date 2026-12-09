using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopList.Maui.Data;
using ShopList.Maui.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopList.Maui.ViewModels
{
    public partial class EditShopListItemViewModel : ObservableObject, IQueryAttributable
    {
        [ObservableProperty]
        private ShopListItem _item;

        protected Func<ShopListItem, Task> ParantReFreshAction { get; set; }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("Item", out var item)) 
            {
                Item = (ShopListItem)item;
            }
            if(query.TryGetValue("ParentRefreshAction", out var parentRefreshAction))
            {
                ParantReFreshAction = (Func<ShopListItem, Task>) parentRefreshAction;
            }
        }

        [RelayCommand]
        public async Task SaveAsync()
        {
            //Aqui se guardara loa nuevos elementos en la base de datos
            await AppSQLiteDatabase.AddAsync(Item);

            //ACTUALIZA EL OBSERVABLECOLLETION DE LA BASE DE DATOS
            await ParantReFreshAction(Item);

            //REGRESAR A LA PANTALLA INICIAL
            Shell.Current.GoToAsync("..");
        }
    }
}
