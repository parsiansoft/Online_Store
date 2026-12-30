
function Purches() 
{
  $("#Purches_Cart").val(1);
  document.getElementById("form_loader").style.display="";
  $("#Redir_btn").click();
}


function Delete_Cart(xid)
{
    if (confirm(" آیا می خواهید رکورد شماره " + xid + " حذف گردد ؟ ") == true)
    {
        $("#Delete_Cart").val(xid);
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