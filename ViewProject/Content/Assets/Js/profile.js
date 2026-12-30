

function Result()
{
    $("#Hidden_State").val($("#Hidden_flag").val());

    if ($("#Hidden_flag").val() == "-1") {

    }

    if ($("#Hidden_flag").val() == "0")
    {
        show_message("کاربر گرامی : ثبت اطلاعات با خطا مواجه شد .", "invalid", "show");
    }

    if ($("#Hidden_flag").val() == "1")
    {
        show_message("کاربر گرامی : اطلاعات با موفقیت به روز رسانی شد .", "valid", "show");
        //setTimeout(function () { window.location.href = "Login"; }, 4000);
    }
}


function show_message(msg, type, show)
{
    $("#message_form").html("<h5>" + msg + "</h5>");
    $("#message_form").attr("class", ("msg_form" + " " + type + " " + show));
}