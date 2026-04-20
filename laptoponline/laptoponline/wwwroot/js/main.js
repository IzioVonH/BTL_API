const container = document.getElementById("productList");

function renderProducts(list) {
    const container = document.getElementById("productList");
    container.innerHTML = "";

    list.forEach(p => {
        container.innerHTML += `
            <div class="product">
                <img src="${p.anh}" />
                <h3>${p.tenSP}</h3>
                <div class="price">${p.giaBan.toLocaleString()} VNĐ</div>
                <button class="btn">Mua ngay</button>
            </div>
        `;
    });
}

// format tiền
function formatPrice(price) {
    return price.toLocaleString('vi-VN') + " VNĐ";
}

// fallback ảnh nếu chưa có
function getImage(p) {
    return p.hinhAnh || "https://via.placeholder.com/300x200";
}

// GỌI API (Điểm bắt đầu) 
//-> Gửi tín hiệu GET lên localhost / api / sanpham 
//-> Program.cs nhận request chưa tại app.MapController() nhận rồi thì 
//-> Request map vào controller đó
//-> Tìm phương thức httpget GetAll()
//-> Controller lấy dữ liệu từ appDbContext thông qua _context.SanPhams.ToList();
//-> rồi return về _context.SanPham.Tolist()
//-> ASP.NET tự convert sang JSON
//-> frontend nhận dữ liệu tại main.js này -> renderProduct để ren ra html
fetch('/api/sanpham')
    .then(res => res.json())
    .then(data => {
        console.log("DATA API:", data);
        renderProducts(data); //Gọi tại đây
    })
    .catch(err => console.error("Lỗi API:", err));