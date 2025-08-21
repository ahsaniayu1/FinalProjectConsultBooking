<%@ Page Title="Consultation" Language="C#" AutoEventWireup="true" CodeBehind="BookConsultation.aspx.cs" Inherits="WebFormClient.BookConsultation" Async="true" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Book a Consultation</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container mt-5">
            <div class="row justify-content-center">
                <div class="col-md-8">
                    <div class="card shadow">
                        <div class="card-header bg-primary text-white">
                            <h4 class="mb-0">Book a Consultation</h4>
                        </div>
                        <div class="card-body">

                            <!-- Dealer -->
                            <div class="mb-3">
                                <label for="ddlDealer" class="form-label">Select Dealer</label>
                                <asp:DropDownList ID="ddlDealer" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlDealer_SelectedIndexChanged"></asp:DropDownList>
                            </div>

                            <!-- Car -->
                            <div class="mb-3">
                                <label for="ddlCar" class="form-label">Select Car</label>
                                <asp:DropDownList ID="ddlCar" runat="server" CssClass="form-select"></asp:DropDownList>
                            </div>

                            <!-- Guest Name -->
                            <div class="mb-3">
                                <label for="txtGuestName" class="form-label">Name</label>
                                <asp:TextBox ID="txtGuestName" runat="server" CssClass="form-control" />
                            </div>

                            <!-- Email -->
                            <div class="mb-3">
                                <label for="txtEmail" class="form-label">Email</label>
                                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" />
                            </div>

                            <!-- Phone -->
                            <div class="mb-3">
                                <label for="txtPhone" class="form-label">Phone</label>
                                <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" TextMode="Phone" />
                            </div>

                            <!-- Consultation Date -->
                            <div class="mb-3">
                                <label for="txtConsultDate" class="form-label">Consult Date</label>
                                <asp:TextBox ID="txtConsultDate" runat="server" CssClass="form-control" TextMode="Date" />
                            </div>

                            <!-- Submit Button -->
                            <asp:Button ID="btnSubmit" runat="server" Text="Book Consultation" CssClass="btn btn-success" OnClick="btnSubmit_Click" />

                            <!-- Message Display -->
                            <div class="mt-3">
                                <asp:Literal ID="ltMessage" runat="server" />
                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
