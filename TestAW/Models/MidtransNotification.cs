public class MidtransNotification
{
    public string transaction_time { get; set; }
    public string transaction_status { get; set; }
    public string transaction_id { get; set; }
    public string status_message { get; set; }
    public string status_code { get; set; }
    public string signature_key { get; set; }
    public string payment_type { get; set; }
    public string order_id { get; set; }
    public string gross_amount { get; set; }
    public string fraud_status { get; set; }
    public string expiry_time { get; set; }
    public string currency { get; set; }
    public string approval_code { get; set; }
    public string bank { get; set; }
    public string card_type { get; set; }
    public string masked_card { get; set; }
    public string eci { get; set; }
    public string channel_response_message { get; set; }
    public string channel_response_code { get; set; }

    public List<VANumber>? va_numbers { get; set; }
    public CustomerDetails customer_details { get; set; }
}

public class CustomerDetails
{
    public string email { get; set; }
    public string full_name { get; set; }
    public string phone { get; set; }
}

public class VANumber
{
    public string bank { get; set; }
    public string va_number { get; set; }
}