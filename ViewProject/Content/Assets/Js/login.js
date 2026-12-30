
function Login()
{
	if ( $("#UserTel").val() == "" || $("#UserPass").val()== "" ) 
		show_message("کاربر گرامی : لطفا اطلاعات کاربری را به صورت کامل وارد نمایید !", "invalid", "show");
	else
	{
		document.getElementById("form_loader").style.display="";
		$("#Redir_btn").click();
	}
}

function Result() {

    $("#Hidden_State").val($("#Hidden_flag").val());

    if ($("#Hidden_flag").val() == "-1") {

    }

    if ($("#Hidden_flag").val() == "0") {
        show_message("کاربر گرامی : نام کاربری یا رمز عبور اشتباه می باشد .", "invalid", "show");
    }

    if ($("#Hidden_flag").val() == "1") {

    }
}


function show_message(msg, type, show) {
    $("#message_form").html("<h5>" + msg + "</h5>");
    $("#message_form").attr("class", ("msg_form" + " " + type + " " + show));
}