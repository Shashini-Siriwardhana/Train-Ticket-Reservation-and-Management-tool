function saveBooking() {
  console.log("save")

  let booking = {

    id: Date.now(),

    date:
      document.getElementById("date").value,

    departureStation:
      document.getElementById("departureStation").value,

    destinationStation:
      document.getElementById("destinationStation").value,

    trainName:
      document.getElementById("trainName").value,

    seatNumber:
      document.getElementById("seatNumber").value,

    ticketPrice:
      document.getElementById("ticketPrice").value,
  };


  let bookings =
    JSON.parse(localStorage.getItem("bookings")) || [];


  bookings.push(booking);


  localStorage.setItem(
    "bookings",
    JSON.stringify(bookings)
  );

  alert("Booking Saved");

  window.location.href = "/Booking";
}

function loadBookings() {
  let bookings = JSON.parse(localStorage.getItem("bookings")) || [];
  let table = document.getElementById(bookingTableBody);
  table.innerHTML = "";
  bookings.forEach(function (booking) {
    let row = `
            <tr>
                <td>${booking.id}</td>
                <td>${booking.date}</td>
                <td>${booking.departureStation}</td>
                <td>${booking.destinationStation}</td>
                <td>${booking.seatNumber}</td>
                <td>${booking.ticketPrice}</td>
                <td>${booking.status}</td>
            </tr>
        `;
    table.innerHTML += row;
  });
}