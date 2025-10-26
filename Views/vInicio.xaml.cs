using static System.Runtime.InteropServices.JavaScript.JSType;

namespace dmejiaS2.Views;

public partial class vInicio : ContentPage
{
	public vInicio()
	{
		InitializeComponent();
	}

    private void btnMostrar_Clicked(object sender, EventArgs e)
    {
		try
		{
            
            
            
            if (pkPaises.SelectedIndex == -1)
            {
                lblError.Text = "ERROR FUERA DE INDICE, SELECCIONE UN PAIS ";
                string fecha = dpFecha.Date.ToString();
                string nombre = txtNombre.Text;
                lblNombre.Text = "NOMBRE = " + nombre;
                lblFecha.Text = "FECHA = " + fecha;
            }
            else {
                
               

                string pais = pkPaises.Items[pkPaises.SelectedIndex].ToString();
                string fecha = dpFecha.Date.ToString();
                string nombre = txtNombre.Text;

                lblNombre.Text = "NOMBRE = " + nombre;
                lblPais.Text = "PAIS = " + pais;
                lblFecha.Text = "FECHA = " + fecha;
            }

            

           
        }
		catch (Exception ex)
		{

            lblError.Text = "ERROR: " + ex.Message;
            
        }
		
    }
}