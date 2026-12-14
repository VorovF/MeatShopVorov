using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace MeatShopVorov
{
    public partial class ProductCard : UserControl
    {
        public ProductCard()
        {
            InitializeComponent();
        }

        // Метод для заполнения карточки данными
        public void SetData(string name, string description, string manufacturer, decimal price, decimal discount, string photoName)
        {
            NameLabel.Text = name;
            DescLabel.Text = description;
            ManufacturerLabel.Text = $"Производитель: {manufacturer}";
            PriceLabel.Text = $"Цена: {price:N2} руб.";

            // Настройка скидки
            if (discount > 0)
            {
                DiscountLabel.Text = $"{discount}%\nскидка";
                DiscountLabel.ForeColor = Color.Red;
            }
            else
            {
                DiscountLabel.Text = "Без\nскидки";
                DiscountLabel.ForeColor = Color.Gray;
            }

            // Загрузка фото
            string imagesFolder = Path.Combine(Application.StartupPath, "Images");
            string fullPath = Path.Combine(imagesFolder, photoName);

            if (!string.IsNullOrEmpty(photoName) && File.Exists(fullPath))
            {
                picImage.Image = Image.FromFile(fullPath);
            }
            else
            {
                picImage.Image = null; // Или заглушка
            }
        }

        // Метод для очистки карточки
        public void Clear()
        {
            NameLabel.Text = "";
            DescLabel.Text = "";
            ManufacturerLabel.Text = "";
            PriceLabel.Text = "";
            DiscountLabel.Text = "";
            picImage.Image = null;
        }
    }
}