
function Result() {

    $("#Hidden_State").val($("#Hidden_flag").val());
    $("#Hidden_name").val($("#Hidden_user").val());
    $("#ProductUser").val($("#Hidden_user").val());
    
    if ($("#Hidden_flag").val() == "-1" && $("#Hidden_user").val() != "-1")
    {

        $("#Hidden_flag").val("1");

        $("#Hidden_State").val($("#Hidden_flag").val());
        $("#Hidden_name").val($("#Hidden_user").val());

        show_message("کاربر گرامی : لیست محصولات و کالاهای ثبت شده را مشاهده می نمایید ...", "valid", "show");
        setTimeout(function () { $("#Redir_btn").click(); }, 1000);
    }
}

function New_Product()
{
       $("#Add_Product").val("1");
       setTimeout(function () { $("#Redir_btn").click(); }, 1000);
}

function Delete_Product(xid)
{
    if (confirm(" آیا می خواهید رکورد شماره " + xid + " حذف گردد ؟ ") == true)
    {
        $("#Delete_Product").val(xid);
        setTimeout(function () { $("#Redir_btn").click(); }, 1000);
        //text = "You pressed OK!";
    }
    else
    {
        //text = "You canceled!";
    }
}


function show_message(msg, type, show) {
    $("#message_form").html("<h5>" + msg + "</h5>");
    $("#message_form").attr("class", ("msg_form" + " " + type + " " + show));
}