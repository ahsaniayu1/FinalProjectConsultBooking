<%@ Page Title="Consultation" Language="C#" AutoEventWireup="true" CodeBehind="BookConsultation.aspx.cs" Inherits="WebFormClient.BookConsultation" Async="true" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Book a Consultation</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />

    <style>
        body {
            background-color: #f8f9fa;
            font-size: 1rem;
        }

        .card {
            border: none;
        }

        .form-label {
            font-weight: 600;
        }

        .btn-success {
            padding: 10px 24px;
            font-size: 1rem;
        }

        .toast-message {
            position: fixed;
            top: 30px;
            left: 50%;
            transform: translateX(-50%);
            z-index: 1050;
            background-color: #198754; /* Bootstrap success green */
            color: white;
            border-radius: 8px;
            font-size: 1.25rem;
            padding: 1rem 1.5rem;
            max-width: 500px;
            width: 90%;
            display: none;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container py-5">
            <div class="row justify-content-center">
                <div class="col-md-8">
                    <div class="card shadow-sm">
                        <div class="card-header bg-primary text-white text-center">
                            <h4 class="mb-0">Book a Consultation</h4>
                        </div>
                        <div class="card-body px-4 py-4">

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
                                <asp:TextBox ID="txtGuestName" runat="server" CssClass="form-control" placeholder="Your full name" />
                            </div>

                            <!-- Email -->
                            <div class="mb-3">
                                <label for="txtEmail" class="form-label">Email</label>
                                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" placeholder="example@domain.com" />
                            </div>

                            <!-- Phone -->
                            <div class="mb-3">
                                <label for="txtPhone" class="form-label">Phone</label>
                                <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" TextMode="Phone" placeholder="e.g. 08123456789" />
                            </div>

                            <!-- Consultation Date -->
                            <div class="mb-4">
                                <label for="txtConsultDate" class="form-label">Consult Date</label>
                                <asp:TextBox ID="txtConsultDate" runat="server" CssClass="form-control" TextMode="Date" />
                            </div>

                            <!-- Submit Button -->
                            <div class="d-grid">
                                <asp:Button ID="btnSubmit" runat="server" Text="Book Consultation" CssClass="btn btn-success" OnClick="btnSubmit_Click" />
                            </div>

                            <!-- Message Display -->
                            <div class="mt-4">
                                <asp:Literal ID="ltMessage" runat="server" />
                            </div>
                            <!-- Back to Home Button -->
                            <div class="mt-4 text-center">
                                <a href="Default.aspx" class="btn btn-outline-secondary">
                                    ← Back to Home
                                </a>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Toast success message -->
        <div id="toastMessage" class="toast-message alert alert-success d-flex justify-content-between align-items-center shadow"
             runat="server" visible="false">
            <span id="toastContent" runat="server" class="fs-5 fw-semibold"></span>
            <button type="button" class="btn-close ms-3" aria-label="Close" onclick="hideToast()"></button>
        </div>

    </form>

    <!-- Bootstrap & Toast Scripts -->
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
    <script>
        function hideToast() {
            const toast = document.getElementById('toastMessage');
            if (toast) {
                toast.style.display = 'none';
            }
        }

        window.addEventListener('DOMContentLoaded', () => {
            const toast = document.getElementById('toastMessage');
            if (toast && toast.offsetParent !== null) {
                toast.style.display = 'flex';
            }
        });
    </script>
</body>
</html>
