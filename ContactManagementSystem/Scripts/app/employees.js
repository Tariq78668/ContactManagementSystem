// The employee list: loading, adding, editing and deleting without a page reload.
$(function () {
    var maxPictureSize = 2.5 * 1024 * 1024;

    var page = $("#employees");
    var form = $("#EmployeeForm");
    var newPicture = "";
    var deleteId = null;

    // Server errors look like { message: "..." }; anything else gets a general text.
    function errorText(xhr) {
        return (xhr.responseJSON && xhr.responseJSON.message) || "Something went wrong. Please try again.";
    }

    function isPicture(address) {
        return /^data:image\/(jpeg|png);base64,/.test(address || "");
    }

    // Values go in with .text(), so a name that contains HTML is shown and never run.
    function buildRow(employee) {
        function cell(content) {
            return $("<td>").append(content);
        }

        function button(style, icon, label, onClick) {
            return $("<button type='button'>")
                .addClass("btn " + style)
                .attr("aria-label", label + " " + employee.EmpName)
                .append($("<span aria-hidden='true'>").addClass("glyphicon " + icon))
                .on("click", onClick);
        }

        var picture = isPicture(employee.EmpImage)
            ? $("<img class='img-thumbnail' width='100'>").attr({ src: employee.EmpImage, alt: employee.EmpName })
            : "";

        return $("<tr>").append(
            $("<td>").text(employee.EmpID),
            $("<td>").text(employee.EmpName),
            $("<td>").text(employee.DepartmentName),
            $("<td>").text(employee.EmpAddress),
            $("<td>").text(employee.EmpContact),
            cell(picture),
            cell(button("btn-warning", "glyphicon-edit", "Edit", function () { openEdit(employee.EmpID); })),
            cell(button("btn-danger", "glyphicon-trash", "Delete", function () { openDelete(employee); }))
        );
    }

    function loadEmployees() {
        return $.getJSON(page.data("list-url"))
            .done(function (employees) {
                $("#EmployeeRows").empty().append(employees.map(buildRow));
                $("#PageMessage").text(employees.length ? "" : "There are no employees yet.");
            })
            .fail(function (xhr) {
                $("#PageMessage").text(errorText(xhr));
            });
    }

    function showPreview(address) {
        var visible = isPicture(address);
        $("#PicturePreview").prop("hidden", !visible).attr("src", visible ? address : null);
    }

    function openForm(title, employee) {
        form[0].reset();
        form.validate().resetForm();
        newPicture = "";
        showPreview(employee && employee.EmpImage);
        $("#EmployeeFormError").text("");
        $("#EmployeeDialogTitle").text(title);
        $("#EmpID").val(employee ? employee.EmpID : 0);

        if (employee) {
            $("#EmpName").val(employee.EmpName);
            $("#EmpAddress").val(employee.EmpAddress);
            $("#EmpContact").val(employee.EmpContact);
            $("#DepartmentID").val(employee.DepartmentID);
        }

        $("#EmployeeDialog").modal("show");
    }

    function openEdit(employeeId) {
        $.getJSON(page.data("get-url"), { employeeId: employeeId })
            .done(function (employee) { openForm("Update Employee Record", employee); })
            .fail(function (xhr) { $("#PageMessage").text(errorText(xhr)); });
    }

    function openDelete(employee) {
        deleteId = employee.EmpID;
        $("#DeleteName").text(employee.EmpName);
        $("#DeleteError").text("");
        $("#DeleteDialog").modal("show");
    }

    $("#AddEmployee").on("click", function () {
        openForm("Add New Employee", null);
    });

    $("#Picture").on("change", function () {
        var input = this;
        var file = input.files[0];
        newPicture = "";
        $("#EmployeeFormError").text("");
        if (!file) {
            return;
        }

        if (file.size > maxPictureSize) {
            input.value = "";
            $("#EmployeeFormError").text("The picture can be 2.5 MB at most.");
            return;
        }

        var reader = new FileReader();
        reader.onload = function () {
            if (isPicture(reader.result)) {
                newPicture = reader.result;
                showPreview(newPicture);
            } else {
                input.value = "";
                $("#EmployeeFormError").text("The picture must be a JPEG or PNG file.");
            }
        };
        reader.readAsDataURL(file);
    });

    form.on("submit", function (event) {
        event.preventDefault();
        if (!form.valid()) {
            return;
        }

        // FormData sends the picture as it is. A normal form post would make it a lot larger.
        var data = new FormData(form[0]);
        data.append("EmpImage", newPicture);

        var save = form.find("button[type=submit]").prop("disabled", true);
        $.ajax({ type: "POST", url: page.data("save-url"), data: data, processData: false, contentType: false })
            .done(function () {
                $("#EmployeeDialog").modal("hide");
                loadEmployees();
            })
            .fail(function (xhr) { $("#EmployeeFormError").text(errorText(xhr)); })
            .always(function () { save.prop("disabled", false); });
    });

    $("#ConfirmDelete").on("click", function () {
        $.post(page.data("delete-url"), {
            employeeId: deleteId,
            __RequestVerificationToken: form.find("[name=__RequestVerificationToken]").val()
        })
            .done(function () {
                $("#DeleteDialog").modal("hide");
                loadEmployees();
            })
            .fail(function (xhr) { $("#DeleteError").text(errorText(xhr)); });
    });

    loadEmployees();
});
