using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CRUD_sencillo.Datos;

namespace CRUD_sencillo
{
    public partial class InventarioProductos : Form
    {
        public InventarioProductos()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            using (InventarioDBEntities db = new InventarioDBEntities())
            {
                Productos p = new Productos();
                p.Producto = txtProducto.Text;
                p.Precio = decimal.Parse(txtPrecio.Text);
                p.Stock = int.Parse(txtStock.Text);

                db.Productos.Add(p);
                db.SaveChanges();
            }

            MessageBox.Show("Producto guardado correctamente");
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            using (InventarioDBEntities db = new InventarioDBEntities())
            {
                
                if (string.IsNullOrWhiteSpace(txtId.Text))
                {
                    dgvProductos.DataSource = db.Productos.ToList();
                }
                else 
                {
                    int id = int.Parse(txtId.Text);
                    Productos p = db.Productos.Find(id);

                    if (p != null)
                    {
                        txtProducto.Text = p.Producto;
                        txtPrecio.Text = p.Precio.ToString();
                        txtStock.Text = p.Stock.ToString();

                        dgvProductos.DataSource = new List<Productos> { p };
                    }
                    else
                    {
                        MessageBox.Show("Producto no encontrado");
                        dgvProductos.DataSource = null;
                    }
                }
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtId.Text);

            using (InventarioDBEntities db = new InventarioDBEntities())
            {
                Productos p = db.Productos.Find(id);

                if (p != null)
                {
                    txtProducto.Text = p.Producto;
                    txtPrecio.Text = p.Precio.ToString();
                    txtStock.Text = p.Stock.ToString();
                }
                else
                {
                    MessageBox.Show("Producto no encontrado");
                }
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Ingrese el Id del producto");
                return;
            }

            int id = int.Parse(txtId.Text);

            using (InventarioDBEntities db = new InventarioDBEntities())
            {
                Productos p = db.Productos.Find(id);

                if (p != null)
                {
   
                    if (!string.IsNullOrWhiteSpace(txtPrecio.Text))
                    {
                        p.Precio = decimal.Parse(txtPrecio.Text);
                    }


                    if (!string.IsNullOrWhiteSpace(txtStock.Text))
                    {
                        p.Stock = int.Parse(txtStock.Text);
                    }

                    if (!string.IsNullOrWhiteSpace(txtProducto.Text))
                    {
                        p.Producto = txtProducto.Text;
                    }

                    db.SaveChanges();
                    MessageBox.Show("Producto actualizado correctamente");
                }
                else
                {
                    MessageBox.Show("Producto no encontrado");
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtId.Text);

            using (InventarioDBEntities db = new InventarioDBEntities())
            {
                Productos p = db.Productos.Find(id);

                if (p != null)
                {
                    db.Productos.Remove(p);
                    db.SaveChanges();
                    MessageBox.Show("Producto eliminado");
                }
                else
                {
                    MessageBox.Show("Producto no encontrado");
                }
            }
        }

        private void txtProducto_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPrecio_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtStock_TextChanged(object sender, EventArgs e)
        {

        }
    }
    }
