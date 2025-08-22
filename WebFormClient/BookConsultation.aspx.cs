using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebFormClient.Models;
using WebFormClient.Services;
using System.Web.UI.HtmlControls;


namespace WebFormClient
{
    public partial class BookConsultation : Page
    {
        private DealersService _dealersService;
        private DealerCarsService _dealerCarsService;
        private GuestService _guestsService;
        private ConsultHistoriesService _consultService;

        protected async void Page_Load(object sender, EventArgs e)
        {
            _dealersService = new DealersService(null);
            _dealerCarsService = new DealerCarsService(null);
            _guestsService = new GuestService();
            _consultService = new ConsultHistoriesService();

            if (!IsPostBack)
            {
                try
                {
                    // Get the dealers data
                    var dealers = await _dealersService.GetDealers();

                    // Bind to dropdown (assuming your dropdown ID is something like ddlDealer)
                    ddlDealer.DataSource = dealers;
                    ddlDealer.DataTextField = "DealerName"; // Replace with actual property name
                    ddlDealer.DataValueField = "DealerId";  // Replace with actual property name
                    ddlDealer.DataBind();

                    // Add default item
                    ddlDealer.Items.Insert(0, new ListItem("Select Dealer", ""));

                    // Start with empty car dropdown
                    ddlCar.Items.Clear();
                    ddlCar.Items.Insert(0, new ListItem("Select Dealer First", ""));
                    ddlCar.Enabled = false;
                }
                catch (HttpRequestException ex)
                {
                    Response.Write($"<div style='color:red'>HTTP Error: {ex.Message}</div>");
                }
            }
        }
        

        //protected async void Page_Load(object sender, EventArgs e)
        //{
        //    _dealerService = new DealersService(null);
        //    _dealerCarService = new DealerCarsService(null);
        //    _guestService = new GuestService();
        //    _consultService = new ConsultHistoriesService();

        //    if (!IsPostBack)
        //    {
        //        await LoadDealersAsync();
        //    }
        //}

        private async Task LoadDealersAsync()
        {
            var dealers = await _dealersService.GetDealers();
            ddlDealer.DataSource = dealers;
            ddlDealer.DataTextField = "DealerName";
            ddlDealer.DataValueField = "DealerId";
            ddlDealer.DataBind();

            ddlDealer.Items.Insert(0, new ListItem("-- Select Dealer --", ""));
        }

        protected async void ddlDealer_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlCar.Items.Clear();

            if (string.IsNullOrEmpty(ddlDealer.SelectedValue))
            {
                ddlCar.Items.Insert(0, new ListItem("Select Dealer First", ""));
                ddlCar.Enabled = false;
                return;
            }

            try
            {
                int dealerId = int.Parse(ddlDealer.SelectedValue);
                var cars = await _dealerCarsService.GetCarsByDealerId(dealerId);

                ddlCar.DataSource = cars;
                ddlCar.DataTextField = "Model"; // Adjust to your DealerCar property name
                ddlCar.DataValueField = "CarId";     // Adjust to your DealerCar property name
                ddlCar.DataBind();

                ddlCar.Items.Insert(0, new ListItem("Select Car", ""));
                ddlCar.Enabled = true;
            }
            catch (Exception ex)
            {
                Response.Write($"<div style='color:red'>Error loading cars: {ex.Message}</div>");
            }
        }

        protected async void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                var guest = new GuestInsert
                {
                    FullName = txtGuestName.Text,
                    Email = txtEmail.Text,
                    Phone = txtPhone.Text
                };

                var createdGuest = await _guestsService.AddGuest(guest);

                var consultation = new ConsultHistoryInsert
                {
                    GuestId = createdGuest.GuestId,
                    DealerCarId = int.Parse(ddlCar.SelectedValue),
                    ConsultDate = DateTime.Parse(txtConsultDate.Text)
                };

                // Now returns ConsultHistory object
                var consultResult = await _consultService.AddConsultationAndGetBookingCode(consultation);

                // Access BookingCode property
                string bookingCode = consultResult?.BookingCode ?? "N/A";

                // Show success message with booking code
                toastMessage.Visible = true;
                toastContent.InnerHtml = $"Consultation booked successfully!<br />Your booking code is: <strong>{bookingCode}</strong>";


                // Optionally clear form
                txtGuestName.Text = "";
                txtEmail.Text = "";
                txtPhone.Text = "";
                txtConsultDate.Text = "";
                ddlDealer.SelectedIndex = 0;
                ddlCar.Items.Clear();
                ddlCar.Items.Insert(0, new ListItem("Select Dealer First", ""));
                ddlCar.Enabled = false;
            }
            catch (Exception ex)
            {
                ltMessage.Text = $"<span class='alert alert-danger'>Error: {ex.Message}</span>";
            }
        }

    }
}
